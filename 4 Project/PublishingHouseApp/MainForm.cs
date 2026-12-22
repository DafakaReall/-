using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace PublishingHouseApp;

public partial class MainForm : Form
{
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly DataGridView _gridBooks = new() { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    private readonly DataGridView _gridAuthors = new() { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    private readonly DataGridView _gridPublishers = new() { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

    public MainForm()
    {
        Text = "PublishingHouse";
        Width = 900;
        Height = 560;

        using var db = new PublishingHouseContext();
        db.Database.EnsureCreated();

        _tabs.TabPages.Add(BuildTab("Books", _gridBooks, OnAddBook, OnEditBook, OnDeleteBook));
        _tabs.TabPages.Add(BuildTab("Authors", _gridAuthors, OnAddAuthor, OnEditAuthor, OnDeleteAuthor));
        _tabs.TabPages.Add(BuildTab("Publishers", _gridPublishers, OnAddPublisher, OnEditPublisher, OnDeletePublisher));

        Controls.Add(_tabs);
        Load += (_, _) => RefreshAllGrids();
    }

    private static TabPage BuildTab(
        string title,
        DataGridView grid,
        Action onAdd,
        Action onEdit,
        Action onDelete)
    {
        var page = new TabPage(title);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(6) };

        var btnAdd = new Button { Text = "Додати", Width = 90 };
        var btnEdit = new Button { Text = "Редагувати", Width = 100 };
        var btnDelete = new Button { Text = "Видалити", Width = 90 };

        btnAdd.Click += (_, _) => onAdd();
        btnEdit.Click += (_, _) => onEdit();
        btnDelete.Click += (_, _) => onDelete();

        panel.Controls.AddRange([btnAdd, btnEdit, btnDelete]);
        page.Controls.Add(grid);
        page.Controls.Add(panel);
        return page;
    }

    private void RefreshAllGrids()
    {
        using var db = new PublishingHouseContext();
        _gridBooks.DataSource = db.GetAllBooks().Select(b => new
        {
            b.Id,
            b.Title,
            Author = b.Author.FullName,
            Publisher = b.Publisher.Name
        }).ToList();

        _gridAuthors.DataSource = db.GetAllAuthors();
        _gridPublishers.DataSource = db.GetAllPublishers();
    }

    private void OnAddAuthor()
    {
        using var dlg = new EntityEditDialog("Новий автор");
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        using var db = new PublishingHouseContext();
        db.Authors.Add(new Author { FullName = dlg.InputValue });
        db.SaveChanges();
        RefreshAllGrids();
    }

    private void OnEditAuthor()
    {
        if (_gridAuthors.CurrentRow?.DataBoundItem is not Author current) return;
        using var dlg = new EntityEditDialog("Редагувати автора", current.FullName);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        using var db = new PublishingHouseContext();
        var item = db.Authors.Find(current.Id);
        if (item is null) return;
        item.FullName = dlg.InputValue;
        db.SaveChanges();
        RefreshAllGrids();
    }

    private void OnDeleteAuthor()
    {
        if (_gridAuthors.CurrentRow?.DataBoundItem is not Author current) return;
        using var db = new PublishingHouseContext();
        var item = db.Authors.Find(current.Id);
        if (item is null) return;
        db.Authors.Remove(item);
        db.SaveChanges();
        RefreshAllGrids();
    }

    private void OnAddPublisher()
    {
        using var dlg = new EntityEditDialog("Нове видавництво");
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        using var db = new PublishingHouseContext();
        db.Publishers.Add(new Publisher { Name = dlg.InputValue });
        db.SaveChanges();
        RefreshAllGrids();
    }

    private void OnEditPublisher()
    {
        if (_gridPublishers.CurrentRow?.DataBoundItem is not Publisher current) return;
        using var dlg = new EntityEditDialog("Редагувати видавництво", current.Name);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        using var db = new PublishingHouseContext();
        var item = db.Publishers.Find(current.Id);
        if (item is null) return;
        item.Name = dlg.InputValue;
        db.SaveChanges();
        RefreshAllGrids();
    }

    private void OnDeletePublisher()
    {
        if (_gridPublishers.CurrentRow?.DataBoundItem is not Publisher current) return;
        using var db = new PublishingHouseContext();
        var item = db.Publishers.Find(current.Id);
        if (item is null) return;
        db.Publishers.Remove(item);
        db.SaveChanges();
        RefreshAllGrids();
    }

    private void OnAddBook()
    {
        using var db = new PublishingHouseContext();
        var authors = db.GetAllAuthors();
        var publishers = db.GetAllPublishers();
        if (authors.Count == 0 || publishers.Count == 0)
        {
            MessageBox.Show("Спочатку додайте хоча б одного автора та видавництво.");
            return;
        }

        using var dlg = new BookEditDialog(authors, publishers);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        db.Books.Add(new Book
        {
            Title = dlg.BookTitle,
            AuthorId = dlg.SelectedAuthorId,
            PublisherId = dlg.SelectedPublisherId
        });
        db.SaveChanges();
        RefreshAllGrids();
    }

    private void OnEditBook()
    {
        var id = GetSelectedBookId();
        if (id is null) return;

        using var db = new PublishingHouseContext();
        var book = db.Books.Find(id.Value);
        if (book is null) return;

        using var dlg = new BookEditDialog(db.GetAllAuthors(), db.GetAllPublishers(), book);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        book.Title = dlg.BookTitle;
        book.AuthorId = dlg.SelectedAuthorId;
        book.PublisherId = dlg.SelectedPublisherId;
        db.SaveChanges();
        RefreshAllGrids();
    }

    private void OnDeleteBook()
    {
        var id = GetSelectedBookId();
        if (id is null) return;

        using var db = new PublishingHouseContext();
        var book = db.Books.Find(id.Value);
        if (book is null) return;
        db.Books.Remove(book);
        db.SaveChanges();
        RefreshAllGrids();
    }

    private int? GetSelectedBookId()
    {
        var val = _gridBooks.CurrentRow?.Cells["Id"]?.Value;
        return val is int id ? id : null;
    }
}

public sealed class EntityEditDialog : Form
{
    private readonly TextBox _txt = new() { Left = 16, Top = 16, Width = 320 };
    public string InputValue => _txt.Text.Trim();

    public EntityEditDialog(string title, string initial = "")
    {
        Text = title;
        Width = 370;
        Height = 140;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;

        _txt.Text = initial;
        var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 176, Top = 54, Width = 75 };
        var btnCancel = new Button { Text = "Скасувати", DialogResult = DialogResult.Cancel, Left = 261, Top = 54, Width = 75 };
        AcceptButton = btnOk;
        CancelButton = btnCancel;

        Controls.AddRange([_txt, btnOk, btnCancel]);
    }
}

public sealed class BookEditDialog : Form
{
    private readonly TextBox _txtTitle = new() { Left = 16, Top = 16, Width = 320 };
    private readonly ComboBox _cmbAuthor = new() { Left = 16, Top = 52, Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cmbPublisher = new() { Left = 16, Top = 88, Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };

    public string BookTitle => _txtTitle.Text.Trim();
    public int SelectedAuthorId => (int)(_cmbAuthor.SelectedValue ?? 0);
    public int SelectedPublisherId => (int)(_cmbPublisher.SelectedValue ?? 0);

    public BookEditDialog(List<Author> authors, List<Publisher> publishers, Book? existing = null)
    {
        Text = existing is null ? "Нова книга" : "Редагувати книгу";
        Width = 370;
        Height = 200;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;

        _cmbAuthor.DataSource = authors;
        _cmbAuthor.DisplayMember = nameof(Author.FullName);
        _cmbAuthor.ValueMember = nameof(Author.Id);

        _cmbPublisher.DataSource = publishers;
        _cmbPublisher.DisplayMember = nameof(Publisher.Name);
        _cmbPublisher.ValueMember = nameof(Publisher.Id);

        if (existing is not null)
        {
            _txtTitle.Text = existing.Title;
            _cmbAuthor.SelectedValue = existing.AuthorId;
            _cmbPublisher.SelectedValue = existing.PublisherId;
        }

        var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 176, Top = 124, Width = 75 };
        var btnCancel = new Button { Text = "Скасувати", DialogResult = DialogResult.Cancel, Left = 261, Top = 124, Width = 75 };
        AcceptButton = btnOk;
        CancelButton = btnCancel;

        Controls.AddRange([_txtTitle, _cmbAuthor, _cmbPublisher, btnOk, btnCancel]);
    }
}