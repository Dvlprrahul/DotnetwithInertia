using BookManagementSystem.Data;
using BookManagementSystem.Models;
using InertiaCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Controllers;

[Route("books")]
public class BooksController : Controller
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    // GET /books
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var books = await _context.Books.OrderBy(b => b.Title).ToListAsync();
        return Inertia.Render("Books/Index", new { books });
    }

    // GET /books/create
    [HttpGet("create")]
    public IActionResult Create()
    {
        return Inertia.Render("Books/Create");
    }

    // POST /books
    [HttpPost("")]
    public async Task<IActionResult> Store([FromBody] Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return new RedirectResult("/books");
    }

    // GET /books/{id}/edit
    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();
        return Inertia.Render("Books/Edit", new { book });
    }

    // PUT /books/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Book book)
    {
        var existing = await _context.Books.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.Isbn = book.Isbn;
        existing.Genre = book.Genre;
        existing.PublishedYear = book.PublishedYear;
        existing.Quantity = book.Quantity;

        await _context.SaveChangesAsync();
        return new RedirectResult("/books");
    }

    // DELETE /books/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return new RedirectResult("/books");
    }
}
