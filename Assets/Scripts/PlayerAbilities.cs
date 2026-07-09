using System;
using Bitgem.Core;
using UnityEngine;

public static class PlayerAbilities
{
    public static Boolean isJumpFound  = false;
    public static Boolean isMassiveJumpFound = false;
    public static Boolean isThrowFound = false;

    public static void SetAbilities(Boolean jump, Boolean massiveJump, Boolean throwing)
    {
        isJumpFound = jump;
        isMassiveJumpFound = massiveJump;
        isThrowFound = throwing;      
    }
}
