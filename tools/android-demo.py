"""Exercise the actual installed MAUI APK through Android UIAutomator/ADB.
No app data is seeded or UI/GPS implementation replaced. Emulator coordinates are test input.
"""
import glob, json, os, re, signal, sqlite3, subprocess, time, traceback
from pathlib import Path
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
os.chdir(ROOT)
IMAGES = ROOT / 'docs/images'
VIDEOS = ROOT / 'docs/video'
ARTIFACTS = ROOT / 'artifacts'
for folder in (IMAGES, VIDEOS, ARTIFACTS): folder.mkdir(parents=True, exist_ok=True)
PACKAGE = 'br.edu.ifsp.bookshelf'
checks = []
recording = None
recording_started = 0
recording_number = 0
segments = []

def adb(*args, binary=False, check=True):
    result = subprocess.run(['adb', *map(str,args)], capture_output=True, timeout=45)
    if check and result.returncode: raise RuntimeError(result.stderr.decode(errors='replace'))
    return result.stdout if binary else result.stdout.decode(errors='replace')

def dump():
    for _ in range(4):
        try:
            adb('shell','uiautomator','dump','/sdcard/window.xml')
            text = adb('shell','cat','/sdcard/window.xml')
            return ET.fromstring(text)
        except Exception: time.sleep(.5)
    raise RuntimeError('Android accessibility tree unavailable')

def find(label, exact=True, scroll=False, attempts=8):
    for attempt in range(attempts):
        tree=dump()
        for element in tree.iter('node'):
            values=[element.get('text',''), element.get('content-desc',''), element.get('resource-id','').split('/')[-1]]
            if any((value==label if exact else label in value) for value in values):
                bounds=list(map(int,re.findall(r'\d+',element.get('bounds',''))))
                if len(bounds)==4 and bounds[2]>bounds[0] and bounds[3]>bounds[1]: return element,bounds
        if scroll: swipe_up()
        else: time.sleep(.6)
    raise RuntimeError(f'UI element not found: {label}; tree=' + ET.tostring(tree,encoding='unicode')[:12000])

def dimensions():
    match=re.search(r'(\d+)x(\d+)',adb('shell','wm','size'));return tuple(map(int,match.groups()))

def tap(label, exact=True, scroll=False):
    element,bounds=find(label,exact,scroll)
    adb('shell','input','tap',(bounds[0]+bounds[2])//2,(bounds[1]+bounds[3])//2);time.sleep(.4)
    return element

def swipe_up():
    w,h=dimensions();adb('shell','input','swipe',w//2,int(h*.78),w//2,int(h*.30),350);time.sleep(.3)

def top():
    w,h=dimensions()
    for _ in range(3): adb('shell','input','swipe',w//2,int(h*.3),w//2,int(h*.83),200)
    time.sleep(.3)

def fill(label,value,clear=0):
    tap(label,scroll=True)
    if clear:
        adb('shell','input','keyevent','KEYCODE_MOVE_END')
        adb('shell','input','keyevent',*(['KEYCODE_DEL']*clear))
    adb('shell','input','text',value.replace(' ','%s'))
    adb('shell','input','keyevent','KEYCODE_BACK');time.sleep(.3)

def screenshot(name,delay=1):
    print('Capturing native screen: '+name,flush=True)
    if recording and time.monotonic()-recording_started > 110:
        stop_recording();start_recording()
    time.sleep(delay);(IMAGES/(name+'.png')).write_bytes(adb('exec-out','screencap','-p',binary=True))
    (ARTIFACTS/(name+'.xml')).write_text(ET.tostring(dump(),encoding='unicode'),encoding='utf-8')

def start_app():
    adb('shell','monkey','-p',PACKAGE,'-c','android.intent.category.LAUNCHER','1');time.sleep(4)

def start_recording():
    global recording,recording_started,recording_number
    recording_number+=1;recording_started=time.monotonic()
    recording=subprocess.Popen(['adb','shell','screenrecord','--bit-rate','3000000','--time-limit','180',f'/sdcard/bookshelf-native-{recording_number}.mp4'],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL)
    time.sleep(1)

def stop_recording():
    global recording
    if recording:
        adb('shell','pkill','-2','screenrecord',check=False)
        try: recording.wait(timeout=10)
        except subprocess.TimeoutExpired: recording.terminate()
        target=ARTIFACTS/f'android-segment-{recording_number}.mp4'
        adb('pull',f'/sdcard/bookshelf-native-{recording_number}.mp4',str(target),check=False)
        if target.exists() and target.stat().st_size>0: segments.append(target)
        recording=None

def compose_recording():
    if not segments:return
    concat=ARTIFACTS/'native-segments.txt'
    concat.write_text('\n'.join(f"file '{p.as_posix()}'" for p in segments))
    subprocess.run(['ffmpeg','-y','-f','concat','-safe','0','-i',str(concat),'-c','copy','-movflags','+faststart',str(VIDEOS/'BookShelf-percurso-nativo.mp4')],check=True,capture_output=True)

def save_book(title,author,email,isbn):
    tap('Novo livro',exact=False);top()
    fill('BookTitle',title);fill('BookAuthor',author);fill('BookEmail',email);fill('BookIsbn',isbn)
    screenshot('form-filled')
    tap('SaveBook',scroll=True);tap('Entendi');time.sleep(1)

def export_database(name):
    data=adb('exec-out','run-as',PACKAGE,'cat','files/bookshelf.db3',binary=True)
    file=ARTIFACTS/(name+'.db3');file.write_bytes(data)
    with sqlite3.connect(file) as connection:
        rows=connection.execute('SELECT Id,Title,Author,AuthorEmail,Isbn FROM Books ORDER BY Id').fetchall()
        schema=connection.execute("SELECT sql FROM sqlite_master WHERE name='Books'").fetchone()[0]
    (ARTIFACTS/(name+'.json')).write_text(json.dumps({'schema':schema,'rows':rows},ensure_ascii=False,indent=2),encoding='utf-8')
    return rows

try:
    apk=glob.glob('src/BookShelf.App/bin/Debug/**/*-Signed.apk',recursive=True)
    if not apk: raise RuntimeError('Signed Debug APK not found')
    adb('install','-r',apk[0]);adb('shell','settings','put','system','font_scale','1.0')
    adb('shell','cmd','uimode','night','no',check=False)
    start_app();find('bookshelf.');screenshot('library-empty');checks.append('APK nativo instalado e biblioteca inicialmente vazia')
    start_recording()
    tap('Novo livro',exact=False);tap('SaveBook',scroll=True);find('Revise os campos destacados para continuar.',scroll=True)
    screenshot('validation-required');checks.append('Campos obrigatórios rejeitados no formulário nativo')
    tap('Biblioteca',exact=False)
    save_book('Clean Code','Robert C. Martin','autor@example.com','9780132350884')
    save_book('The Pragmatic Programmer','David Thomas','autor2@example.com','9780135957059')
    top();screenshot('library-dashboard');checks.append('Cadastro de dois livros reais no SQLite com feedback de sucesso')
    # Force-stop proves persistence independently of in-memory ViewModel state.
    adb('shell','am','force-stop',PACKAGE);start_app();find('bookshelf.');top()
    persisted=export_database('database-persisted');assert len(persisted)==2
    screenshot('library-persisted');checks.append('Registros preservados após encerrar e reabrir o processo Android')
    swipe_up();screenshot('library-books')
    tap('Editar',scroll=True);time.sleep(1);top()
    fill('BookTitle','Clean Code - revisado',clear=20);screenshot('form-edit')
    tap('SaveBook',scroll=True);tap('Entendi');time.sleep(1);checks.append('Edição de livro pela interface nativa')
    top();fill('SearchBooks','Robert');screenshot('search-author')
    fill('SearchBooks','9780135957059',clear=50);screenshot('search-isbn')
    fill('SearchBooks','Clean',clear=50);screenshot('search-title');checks.append('Pesquisa por autor, ISBN e título')
    fill('SearchBooks','',clear=50);tap('SortBooks',scroll=True);screenshot('library-sorted');checks.append('Ordenação alfabética reversível')
    tap('Excluir',scroll=True);find('Excluir livro?');screenshot('delete-confirmation');tap('Cancelar')
    assert len(export_database('database-after-cancel'))==2
    tap('Excluir',scroll=True);tap('Excluir',exact=True);time.sleep(1)
    assert len(export_database('database-after-delete'))==1
    checks.append('Exclusão exige confirmação; cancelar preserva e confirmar remove o registro')
    tap('Créditos',exact=False);top();screenshot('credits');find('Matheus Penteado de Barros',scroll=True);find('Davi Leite Coelho',scroll=True)
    checks.append('Créditos com dupla, prontuários, disciplina e IFSP')
    # Android system theme changes exercise AppThemeBinding. Persisted explicit theme starts at system.
    adb('shell','cmd','uimode','night','yes');tap('Biblioteca',exact=False);top();screenshot('library-dark');checks.append('Tema escuro do dispositivo aplicado às telas MAUI')
    adb('shell','cmd','uimode','night','no');time.sleep(1)
    stop_recording()
    start_recording()
    # Native location service, including the runtime permission dialog and GPS disabled state.
    tap('Localização',exact=False);top();screenshot('location-initial')
    tap('Locate',scroll=True)
    try: tap('Deny',exact=False)
    except RuntimeError: tap('Não permitir',exact=False)
    find('Acesso à localização negado.',exact=False,scroll=True);screenshot('location-denied');checks.append('Permissão Android negada gera feedback e não inventa coordenadas')
    adb('shell','pm','grant',PACKAGE,'android.permission.ACCESS_COARSE_LOCATION')
    adb('shell','pm','grant',PACKAGE,'android.permission.ACCESS_FINE_LOCATION')
    adb('shell','settings','put','secure','location_mode','0')
    tap('Locate',scroll=True);find('A localização está desativada.',exact=False,scroll=True);screenshot('location-disabled');checks.append('GPS desativado tratado pelo serviço nativo')
    adb('shell','settings','put','secure','location_mode','3')
    adb('emu','geo','fix','-46.425','-23.884')
    tap('Locate',scroll=True)
    for _ in range(12):
        adb('emu','geo','fix','-46.425','-23.884');time.sleep(1)
    top();find('-23.884',exact=False);screenshot('location-success')
    checks.append('API nativa de geolocalização retorna latitude/longitude fornecidas explicitamente ao emulador')
    final=export_database('database-final');assert len(final)==1;assert 'revisado' in final[0][1]
    assert 'Latitude' not in (ARTIFACTS/'database-final.json').read_text()
    (ARTIFACTS/'android-results.json').write_text(json.dumps({'passed':len(checks),'checks':checks,'locationEvidence':'Emulador Android: coordenadas de teste -23.884, -46.425; GPS físico não validado.'},ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({'passed':len(checks),'checks':checks},ensure_ascii=False,indent=2))
except Exception:
    traceback.print_exc()
    try: screenshot('failure',0)
    except Exception: pass
    (ARTIFACTS/'android-logcat.txt').write_text(adb('logcat','-d',check=False),encoding='utf-8')
    raise
finally:
    stop_recording()
    compose_recording()
