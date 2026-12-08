namespace TagsCloud.Application.Abstractions;

/// <summary>Точка расширения для лемматизации; реализация может подключить словарь/службу морфологии</summary>
public interface IWordFormReducer
{
    string Reduce(string word);
}
