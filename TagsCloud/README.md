# TagsCloud: запуск

CLI: `dotnet run --project TagsCloud -- --input=words.txt --output=cloud.png --algorithm=circular --format=png --size=1200x800 --font=Arial --min-font=12 --max-font=64 --colors=#2F4F4F,#B22222`

GUI: `dotnet run --project TagsCloud -- --gui`

Формат определяется явно через `--format` (`png`, `jpg`, `jpeg`). Поддерживаемые источники — `.txt`, `.docx`.

