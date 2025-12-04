//*****************************************************************************
//** 2211. Count Collisions on a Road                               leetcode **
//*****************************************************************************
//** Cars on the road slide left and right with reckless intuition,          **
//** But trim the calm ones at the edges for a cleaner composition;          **
//** Count the steadies in the middle to complete the mathematic mission     **
//**And what’s left bumping into each other? That’s your grand collision     **
//*****************************************************************************

int countCollisions(char* directions) {
    int n = strlen(directions);
    int l = 0;
    int r = n - 1;

    while (l < n && directions[l] == 'L')
    {
        l++;
    }

    while (r >= 0 && directions[r] == 'R')
    {
        r--;
    }

    if (r < l)
    {
        return 0;
    }

    int countS = 0;
    for (int i = l; i <= r; i++)
    {
        if (directions[i] == 'S')
        {
            countS++;
        }
    }

    return (r - l + 1) - countS;
}