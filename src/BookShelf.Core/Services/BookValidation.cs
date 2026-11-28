using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using BookShelf.Core.Models;

namespace BookShelf.Core.Services;
public static class BookValidation
{
    public static string NormalizeIsbn(string? value) => Regex.Replace(value ?? "", @"[\s-]", "").ToUpperInvariant();
    public static bool IsValidIsbn(string? value)
    {
        var isbn = NormalizeIsbn(value);
        if (isbn.Length == 10 && isbn[..9].All(char.IsAsciiDigit) && (char.IsAsciiDigit(isbn[9]) || isbn[9] == 'X'))
            return isbn.Select((c, i) => (10 - i) * (c == 'X' ? 10 : c - '0')).Sum() % 11 == 0;
        if (isbn.Length != 13 || !isbn.All(char.IsAsciiDigit) || !(isbn.StartsWith("978") || isbn.StartsWith("979"))) return false;
        return isbn.Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum() % 10 == 0;
    }
    public static Dictionary<string, string> Validate(Book book)
    {
        var errors = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(book.Title) || book.Title.Trim().Length > 180) errors[nameof(Book.Title)] = "Informe o nome do livro (até 180 caracteres).";
        if (string.IsNullOrWhiteSpace(book.Author) || book.Author.Trim().Length > 120) errors[nameof(Book.Author)] = "Informe o nome do autor (até 120 caracteres).";
        var email = book.AuthorEmail.Trim();
        if (email.Length > 254 || !new EmailAddressAttribute().IsValid(email) || !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
            errors[nameof(Book.AuthorEmail)] = "Informe um e-mail válido para o autor.";
        if (!IsValidIsbn(book.Isbn)) errors[nameof(Book.Isbn)] = "Informe um ISBN-10 ou ISBN-13 válido, incluindo o dígito verificador.";
        return errors;
    }
}
