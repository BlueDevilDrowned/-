
using UnityEngine;

public class Gloable 
{
    //BGM
    public const string FalseKingAudio = "Audios/Boss/FalseKnightAudio";
    public const string TitleAudio = "Audios/Other/Tile";
    //Player
    public const string PlayerRun = "Audios/Player/PlayerRun";
    public const string PlayerJump = "Audios/Player/PlayerJump";
    public const string PlayerFalling = "Audios/Player/PlayerFalling";
    public const string PlayerSoftLand = "Audios/Player/PlayerSoftLand";
    public const string AttackAir= "Audios/Others/sword_3";
    public const string AttackHard = "Audios/Others/sword_hit_reject";
    public const string Dash= "Audios/Others/hero_dash";
    public const string PlayerInjured = "Audios/Player/PlayerInjured";
    public const string PlayerDeath = "Audios/Player/PlayerDeath";
    public const string PlayerRecover= "Audios/Others/hero_wings";
    //attack
    public const string FalseKingAttackAudio01="Audios/Boss/FalseKnightAttackAudio01";
    public const string FalseKingAttackAudio02 = "Audios/Boss/FalseKnightAttackAudio02";
    public const string FalseKingAttackAudio03 = "Audios/Boss/FalseKnightAttackAudio03";
    public const string FalseKingAttackAudio04 = "Audios/Boss/FalseKnightAttackAudio04";
    public const string FalseKingAttackAudio05 = "Audios/Boss/FalseKnightAttackAudio05";
    //
    public const string FalseKingDamageAudio="Audios/Boss/FalseKnightDamageAudio";
    public const string FalseKingJumpAudio = "Audios/Boss/FalseKnightJumpAudio";
    public const string FalseKingLandAudio = "Audios/Boss/FalseKnightLandAudio";
    public const string FalseKingStrikeGround = "Audios/Boss/FalseKnightStrikeGround";
    public const string FalseKingStunInjure= "Audios/Boss/FalseKnightStunHitAudio";
    public const string FalseKnightDeathAudio = "Audios/Boss/FalseKnightDeathAudio";
    public const string doorCloseAudio = "Audios/Others/geo_rock_hit_2";
    //
    public const string EnemyDamageAudio = "Audios/Enemy/EnemyDamageAudio";
    public const string UIConfirmAudio = "Audios/Others/ui_button_confirm";
    static public string GetBossAttackAudio()
    {
        int i=Random.Range(0, 5);
        switch (i)
        {
            case 0:
                return FalseKingAttackAudio01;
            case 1:
                return FalseKingAttackAudio02;
            case 2:
                return FalseKingAttackAudio03;
            case 3:
                return FalseKingAttackAudio04;
            case 4:
                return FalseKingAttackAudio05;
            default:
                return FalseKingAttackAudio01;
        }
    }
}
