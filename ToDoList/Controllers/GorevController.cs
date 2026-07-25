using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList.Models;

namespace ToDoList.Controllers;

public class GorevController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index(string filter = "all")
    {
        var query = context.ToDos.AsQueryable();

        query = filter switch
        {
            "pending" => query.Where(t => !t.Tamamlandi),
            "done" => query.Where(t => t.Tamamlandi),
            _ => query
        };

        var todos = await query.OrderByDescending(t => t.OlusturulmaTarihi).ToListAsync();
        return View(todos);
    }
    public PartialViewResult Head() => PartialView();
    public async Task<IActionResult> Details(int id)
    {
        var gorevler = await context.ToDos.FirstOrDefaultAsync(t => t.ToDoId == id);
        if (gorevler == null) return NotFound();

        return View(gorevler);
    }
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Baslik,Aciklama,Onemli")] ToDo toDo)
    {
        if (ModelState.IsValid)
        {
            context.Add(toDo);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(toDo);
    }
    public async Task<IActionResult> Edit(int id)
    {
        var todo = await context.ToDos.FindAsync(id);
        if (todo == null) return NotFound();
        return View(todo);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ToDoId,Baslik,Aciklama,Tamamlandi,Onemli,OlusturulmaTarihi,TamamlanmaTarihi")] ToDo toDo)
    {
        if (id != toDo.ToDoId) return NotFound();
        if (toDo.Tamamlandi && toDo.TamamlanmaTarihi == default)
            toDo.TamamlanmaTarihi = DateTime.Now;
        if (ModelState.IsValid)
        {
            try
            {
                context.Update(toDo);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!context.ToDos.Any(t => t.ToDoId == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        return View(toDo);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var todo = await context.ToDos.FirstOrDefaultAsync(t => t.ToDoId == id);
        if (todo == null) return NotFound();

        return View(todo);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var todo = await context.ToDos.FindAsync(id);
        if (todo != null) context.ToDos.Remove(todo);

        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleTamamlandi(int id)
    {
        var todo = await context.ToDos.FindAsync(id);
        if (todo == null) return NotFound();

        todo.Tamamlandi = !todo.Tamamlandi;
        todo.TamamlanmaTarihi = todo.Tamamlandi ? DateTime.Now : default;

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
