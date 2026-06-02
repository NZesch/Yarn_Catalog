# yarn object:
#   - color, length (for now)

from typing import Set

# yarn class for yarn
class Yarn:
    def __init__(self, color: str, length: int):
        self.color = color
        self.length = length

    def __str__(self):
        return "Yarn: {color: " + self.color + ", length: " + str(self.length) + "}"

# merge two sorted lists together
def merge(first: list[Yarn], second: list[Yarn]):
    len_first = len(first)
    len_second = len(second)

    i, j = 0, 0

    sorted: list[Yarn] = []
    while i < len_first and j < len_second:
        if first[i].length > second[j].length:
            sorted.append(first[i])
            i = i + 1
        else:
            sorted.append(second[j])
            j = j + 1
    
    while i < len_first:
        sorted.append(first[i])
        i = i + 1
    
    while j < len_second:
        sorted.append(second[j])
        j = j + 1
    
    return sorted

# sort a list (descending)
def merge_sort(lst: list[Yarn]):
    if len(lst) == 0 or len(lst) == 1:
        return lst
    
    lst_len = len(lst)

    first = lst[0 : lst_len // 2]
    second = lst[lst_len // 2 :]

    first_sorted = merge_sort(first)
    second_sorted = merge_sort(second)

    return merge(first_sorted, second_sorted)


# recursive dfs
def dfs(yarns: list[Yarn], lengths: list[int], visited: set[int], cur_ind: int, depth: int, max_depth: int, cur_result: list[Yarn], results: list[list[Yarn]]):
    print("depth: ", depth)
    if depth == max_depth:
        cur_result.append(yarns[cur_ind])
        results.append(cur_result)
        return
    
    # add to discovered and to result
    visited.add(yarns[cur_ind])
    cur_result.append(yarns[cur_ind])

    # for all ones that are greater than the current length
    i = 0
    while i < len(yarns) and yarns[i].length >= lengths[depth]:
        if not yarns[i] in visited:
            dfs(yarns, lengths, visited, i, depth + 1, max_depth, cur_result.copy(), results)
        i = i + 1

    visited.remove(yarns[cur_ind])
    return results


# dfs setup
def dfs_setup(yarns: list[Yarn], lengths: list[int]) -> list[Yarn]:
    if (len(lengths) == 0):
        return []
    
    first_len = lengths[0]
    visited: set[int] = set() # will store indices of the ones
    yarns_sorted = merge_sort(yarns)
    # TODO: sort lengths?

    print("yarns_sorted: ")
    for y in yarns_sorted:
        print(y)

    i = 0
    res = []
    while i < len(yarns_sorted) and yarns_sorted[i].length >= lengths[0]:
        res = res + dfs(yarns_sorted, lengths, visited, i, 1, len(lengths), [], [])
        i = i + 1
    
    return res


def main():
    yarn_list = [Yarn("red", 6), Yarn("yellow", 7), Yarn("green", 8), Yarn("orange", 9), Yarn("purple", 10), Yarn("brown", 12)]

    result = dfs_setup(yarn_list, [10, 8, 6])
    
    print("RESULTS:")
    i = 1
    for r in result:
        print(f"result number {i}")
        for yarn in r:
            print(yarn)
        i = i + 1

if __name__ == '__main__':
    main()