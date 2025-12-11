using Fusion;
using UnityEngine;

//Este struct es la informacion que el runner va a enviar a los demás clientes
public struct NetworkInfoData : INetworkInput //Network inpuit es la interfaz que phootn lee para enviar los inputs
{
    public Vector3 move;
    public Vector3 rotation;
    public bool isRunning;

    public bool reloading;
    public bool shoot;
}
