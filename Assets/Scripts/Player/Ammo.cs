using UnityEngine;
using TMPro;
using System.Collections;
using StarterAssets;

public class Ammo : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI currentAmmoText;
    [SerializeField] TextMeshProUGUI totalAmmoText;
    [SerializeField] WeaponSO startingWeaponSO;
    WeaponSO currentWeaponSo;
    public int currentAmmo;
    public int totalAmmo;
    StarterAssetsInputs starterAssetsInputs;
    void Start()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        currentWeaponSo = startingWeaponSO;
        currentAmmo = currentWeaponSo.MagzineSize;
        totalAmmo = 0;
        UpdateAmmoUI(totalAmmo, totalAmmoText);
        UpdateAmmoUI(currentAmmo, currentAmmoText);
        StartCoroutine(ReloadAmmo());
    }
    IEnumerator ReloadAmmo()
    {
        while (true)
        {
            if(starterAssetsInputs.reload) {
                int ammoToLoad = currentWeaponSo.MagzineSize - currentAmmo;
                int ammoToMove = Mathf.Min(ammoToLoad, totalAmmo);
                currentAmmo += ammoToMove;
                totalAmmo -= ammoToMove;
                
                UpdateAmmoUI(totalAmmo, totalAmmoText);
                UpdateAmmoUI(currentAmmo, currentAmmoText); 
                starterAssetsInputs.ReloadInput(false);
                yield return null;
            }
            yield return null;
        }
    }
    public void AdjustAmmo(WeaponSO weaponSO)
    {
        currentWeaponSo = weaponSO;
        currentAmmo = currentWeaponSo.MagzineSize;
        totalAmmo = 0;
        UpdateAmmoUI(currentAmmo, currentAmmoText);
        UpdateAmmoUI(totalAmmo, totalAmmoText);
    }
    public void UpdateCurrentAmmo(int amount)
    {
        currentAmmo += amount;
        UpdateAmmoUI(currentAmmo, currentAmmoText);
    }
    public void UpdateTotalAmmo(int amount)
    {
        totalAmmo += amount;
        UpdateAmmoUI(totalAmmo, totalAmmoText);
    }
    void UpdateAmmoUI(int ammo, TextMeshProUGUI ammoText)
    {
        ammoText.text = ammo.ToString("D2");
    }
}
