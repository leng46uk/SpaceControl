using UnityEngine;

public static class UtilitiesArray
{
    /// <summary>
    /// Returns the index of the first matching item in the array.
    /// Returns -1 if no match is found.
    /// Logs an error if multiple matches are found.
    /// </summary>
    public static int GetArrayIndex<T>(T[] array, T searchItem)
    {
        if (array == null)
        {
            Debug.LogError("GetArrayIndex: array is null.");
            return -1;
        }

        int found_index = -1;
        int match_count = 0;

        for (int i = 0; i < array.Length; i++)
        {
            if (Equals(array[i], searchItem))
            {
                match_count++;

                if (found_index == -1)
                {
                    found_index = i;
                }
            }
        }

        if (match_count > 1)
        {
            Debug.LogError(
                $"FindUniqueIndex: duplicate matches found for item [{searchItem}]. " +
                $"Match count = {match_count}."
            );
        }

        return found_index;
    }


    /// <summary>
    /// Returns the index of the first GameObject whose name matches.
    /// Returns -1 if no match is found.
    /// Logs an error if multiple matches are found.
    /// </summary>
    public static int GetIndexOfGameObjectByName( GameObject[] array, string searchName)
    {
        if (array == null)
        {
            Debug.LogError("GetGameObjectIndexByName: array is null !");
            return -1;
        }

        if (string.IsNullOrEmpty(searchName))
        {
            Debug.LogError("GetGameObjectIndexByName: searchName is null or empty !");
            return -1;
        }

        int foundIndex = -1;
        int matchCount = 0;

        for (int i = 0; i < array.Length; i++)
        {
            GameObject go = array[i];

            if (go == null)
            {
                continue;
            }

            if (go.name == searchName)
            {
                matchCount++;

                if (foundIndex == -1)
                {
                    foundIndex = i;
                }
            }
        }

        if (matchCount > 1)
        {
            Debug.LogError(
                $"GetGameObjectIndexByName: duplicate matches found for name [{searchName}]. " +
                $"Match count = {matchCount}."
            );
        }

        return foundIndex;
    }



}