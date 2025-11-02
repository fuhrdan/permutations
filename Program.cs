//*****************************************************************************
//** 46. Permutations                                               leetcode **
//*****************************************************************************
//** Each number dances, swaps its place,                                    **
//** A whirl of order, shifting space.                                       **
//** From one through six, the paths unfold,                                 **
//** All fates of numbers, bright and bold.                                  **
//*****************************************************************************
//#include <stdio.h>
//#include <stdlib.h>

void swap(int* a, int* b)
{
    int tmp = *a;
    *a = *b;
    *b = tmp;
}

void backtrack(int* nums, int numsSize, int** result, int* returnSize, int** returnColumnSizes, int start)
{
    if (start == numsSize)
    {
        int* permutation = (int*)malloc(numsSize * sizeof(int));
        for (int i = 0; i < numsSize; i++)
            permutation[i] = nums[i];

        result[*returnSize] = permutation;
        (*returnColumnSizes)[*returnSize] = numsSize;
        (*returnSize)++;
        return;
    }

    for (int i = start; i < numsSize; i++)
    {
        swap(&nums[start], &nums[i]);
        backtrack(nums, numsSize, result, returnSize, returnColumnSizes, start + 1);
        swap(&nums[start], &nums[i]);
    }
}

int** permute(int* nums, int numsSize, int* returnSize, int** returnColumnSizes)
{
    int total = 1;
    for (int i = 2; i <= numsSize; i++)
        total *= i;

    int** retval = (int**)malloc(total * sizeof(int*));
    *returnColumnSizes = (int*)malloc(total * sizeof(int));
    *returnSize = 0;

    backtrack(nums, numsSize, retval, returnSize, returnColumnSizes, 0);

    return retval;
}

/* Example test
int main(void)
{
    int nums[] = {1, 2, 3};
    int numsSize = 3;
    int returnSize;
    int* returnColumnSizes;

    int** res = permute(nums, numsSize, &returnSize, &returnColumnSizes);

    for (int i = 0; i < returnSize; i++)
    {
        printf("[");
        for (int j = 0; j < returnColumnSizes[i]; j++)
        {
            printf("%d", res[i][j]);
            if (j < returnColumnSizes[i] - 1)
                printf(",");
        }
        printf("]\n");
        free(res[i]);
    }

    free(res);
    free(returnColumnSizes);
    return 0;
}
*/
