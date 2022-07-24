using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StatusScreen : MonoBehaviour
{
    [SerializeField] List<TMP_Text> statusTexts;
    public void UpdateDisplay(PlayerController player)
    {
        foreach (var label in statusTexts)
        {
            switch (label.gameObject.name)
            {
                case "PlayerName":
                    label.text = $"Name: {player.name}";
                    break;
                case "PlayerLevelInfo":
                    label.text = $"Level: {player.player.Level}\n" +
                        $"HP: {player.player.CurrentHP}/{player.player.MaxHp}\n" +
                        $"Attack: {player.player.GetModifiedAttack()}\n" +
                        $"Defense: {player.player.GetModifiedDefense()}";
                    break;
                case "Weapon":
                    label.text = $"Weapon: {player.equipmentManager.currentEquipment[0].Name}";
                    break;
                case "Armour":
                    label.text = $"Armour: {player.equipmentManager.currentEquipment[1].Name}";
                    break;
                 default:
                    break;
            }         
        }

    }


}
