using System;
using System.Text;
using UnityEngine;
using TMPro;
public class Cryptor : MonoBehaviour
{
    [SerializeField] private TMP_Text displayText;
    private string _initialText =
        "Cats are j*st h*ge kittens and n$othing else. These cr$azy animals ar$e preferred by a h*ge part of those who keep animals at home. People alw$ays thin$k that cats are lazy animals that lik$e t$o spend their ent$ire life sitting by the wind$ow, all day long.>" +
        "We have all heard that ca$ts live an average of 8 years, b*t that is no$t the entire tr*th. This n*mber is only ave$rage, cats live 12 ye$ars and more on a$verage. Cats are s$ocial a$nimals, they live with other cats and th$ey als$o$ live with h*mans and other anim$als as well.>" +
        "Cats live *p to 40 ho*rs a week, so they can not even be c$onsidered as lazy. They play with other animals and they spend tim$e sleeping or lo*nging aro*nd. They enjoy long walks a$nd we all$ know cats will.>" +
        "It is easy to bring a kitten home, b*t it is not so $easy to raise and raise a worthy member of mo$dern society and make a decent cat o*t of a $baby. Before yo* bring a new cat home, it is im$portant to know how to take care of them and train them properly.>" +
        "They req*ire the p$roper space, shelter and toys. Cats can be kept in a normal room with doors and wind$ows open, b*t don’t expo$se them $to the we$ather. If yo* want them to play o*tside and go on long walks, keep them inside the ho*se. The ho*se m*st be clean, a$nd food and water m*st alwa$ys be availa$ble. If yo* want yo*r cat to like yo*, yo* m*st be nice $to him or her.>" +
        "A $cat is a *niq*e creat*re, she has different needs and a different disposition. If yo* choose$ the wrong one to k$eep, yo* mig$ht regret it. Cats are an im$portant part of o*r world, an$d we have to give them the$ right ed*ca$tion.zzz";
    private string _currentText;
    private void Start()
    {
        ResetText();
    }

    public void Decrypt()
    {
        _currentText = _currentText.Replace('*', 'u');
        UpdateUI();
    }

    public void Peel()
    {
        _currentText = _currentText.Replace("$", "");

        if (_currentText.EndsWith("z"))
        {
            _currentText = _currentText.TrimEnd('z');
        }

        UpdateUI();
    }

    public void Correct()
    {
        _currentText = _currentText.Replace(">", "\n\n");
        UpdateUI();
    }

    public void Encrypt()
    {
        string step1 = _currentText.Replace(" ", "#");

        StringBuilder sb = new StringBuilder();
        foreach (char c in step1)
        {
            sb.Append((char)(c + 2));
        }
        string step2 = sb.ToString();

        char[] chars = step2.ToCharArray();
        Array.Reverse(chars);

        _currentText = new string(chars);
        UpdateUI();
    }

    public void ResetText()
    {
        _currentText = _initialText;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (displayText != null)
        {
            displayText.text = _currentText;
        }
    }
}
