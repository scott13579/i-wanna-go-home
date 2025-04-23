using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDetailDataProvider
{
    object GetDetailData(); // object 대신 구체적인 타입을 써도 됨
}
