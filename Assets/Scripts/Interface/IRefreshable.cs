using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IRefreshable
{
   public void InitData(ProductBase product);
   public void Refresh();
}
