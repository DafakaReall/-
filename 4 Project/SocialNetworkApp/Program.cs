using SocialNetworkApp;

await using var db = new SocialDbContext();
var social = new SocialService(db);
await social.InitSeedAsync();

int currentUserId = 1;

while (true)
{
    Console.WriteLine($"\n[Користувач #{currentUserId}] 1-Пошук друзів | 2-Пошук людей | 3-Профіль+стіна | 4-Додати в друзі | 5-Видалити з друзів | 6-Написати | 7-Повідомлення | 8-Пошук повідомлень | 9-Видалити повідомлення | 10-Налаштування профілю | 11-Пост на стіну | 12-Змінити активного юзера | 0-Вихід");
    Console.Write("> ");
    var cmd = Console.ReadLine()?.Trim();
    if (cmd == "0") return;

    switch (cmd)
    {
        case "1":
            Console.Write("Ім'я: ");
            foreach (var u in await social.SearchFriendsAsync(currentUserId, Console.ReadLine() ?? ""))
                Console.WriteLine($"#{u.Id} {u.UserName}");
            break;
        case "2":
            Console.Write("Ім'я: ");
            foreach (var u in await social.SearchStrangersAsync(currentUserId, Console.ReadLine() ?? ""))
                Console.WriteLine($"#{u.Id} {u.UserName}");
            break;
        case "3":
            Console.Write("Id профілю: ");
            var p = await social.GetProfileWithWallAsync(int.Parse(Console.ReadLine() ?? "1"));
            if (p is null) break;
            Console.WriteLine($"{p.UserName}, {p.Age} р. | {p.Bio}");
            foreach (var post in p.WallPosts) Console.WriteLine($"  [Стіна] {post.Content}");
            break;
        case "4":
            Console.Write("Id друга: ");
            await social.AddFriendAsync(currentUserId, int.Parse(Console.ReadLine() ?? "0"));
            break;
        case "5":
            Console.Write("Id друга: ");
            await social.RemoveFriendAsync(currentUserId, int.Parse(Console.ReadLine() ?? "0"));
            break;
        case "6":
            Console.Write("Кому (Id): ");
            var toId = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Текст: ");
            await social.SendMessageAsync(currentUserId, toId, Console.ReadLine() ?? "");
            break;
        case "7":
            foreach (var m in await social.GetMessagesAsync(currentUserId))
                Console.WriteLine($"#{m.Id} [{m.SenderId}->{m.ReceiverId}]: {m.Text}");
            break;
        case "8":
            Console.Write("Ключове слово: ");
            foreach (var m in await social.SearchMessagesAsync(currentUserId, Console.ReadLine() ?? ""))
                Console.WriteLine($"#{m.Id}: {m.Text}");
            break;
        case "9":
            Console.Write("Id повідомлення: ");
            await social.DeleteMessageAsync(currentUserId, int.Parse(Console.ReadLine() ?? "0"));
            break;
        case "10":
            Console.Write("Ім'я: "); var name = Console.ReadLine() ?? "";
            Console.Write("Вік: "); var age = int.Parse(Console.ReadLine() ?? "18");
            Console.Write("Про себе: "); var bio = Console.ReadLine();
            await social.UpdateProfileAsync(currentUserId, name, age, bio);
            break;
        case "11":
            Console.Write("Id стіни: "); var ownerId = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Текст: "); var text = Console.ReadLine() ?? "";
            var ok = await social.AddWallPostAsync(currentUserId, ownerId, text);
            Console.WriteLine(ok ? "Опубліковано." : "Писати на стіні може лише власник профілю.");
            break;
        case "12":
            Console.Write("Новий активний Id: ");
            currentUserId = int.Parse(Console.ReadLine() ?? "1");
            break;
    }
}
}