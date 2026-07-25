namespace ToDoList.Models;

public class ToDo
{
    public int ToDoId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public bool Tamamlandi { get; set; }
    public bool Onemli { get; set; }
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
    public DateTime TamamlanmaTarihi { get; set; }
}
