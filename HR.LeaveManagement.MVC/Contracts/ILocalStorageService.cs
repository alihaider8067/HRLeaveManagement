using System.Collections.Generic;

namespace HR.LeaveManagement.MVC.Contracts;

public interface ILocalStorageService
{
    void SetStorageValue<T>(string key, T value);

    T? GetStorageValue<T>(string key);

    void ClearStorage(List<string> keys);

    bool Exists(string key);
}