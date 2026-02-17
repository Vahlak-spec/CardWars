using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICardController
{
    public void Lose();
    public void Expulsion();
    public void Lifedraw(CardBase card);
    public void Deflection(int damage);
    public void Mulligan();
    public void Ricochet();
    public void Permutation(CardBase cartBase);
    public void Lifedrain(CardBase cartBase);
}
