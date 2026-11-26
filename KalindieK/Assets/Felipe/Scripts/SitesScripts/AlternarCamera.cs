using UnityEngine;
using Unity.Cinemachine;

public class AlternarCamera : MonoBehaviour
{
    [Header("Câmeras")]
    [SerializeField] private CinemachineCamera cameraMenu;
    [SerializeField] private CinemachineCamera cameraPC;

    [Header("PC Button")]
    [SerializeField] private PCButton pcButton;

    [Header("Colliders que bloqueiam o clique")]
    [Tooltip("Colliders do PC/tela que são desativados ao entrar, para não bloquear os botões")]
    [SerializeField] private Collider[] collidersParaDesativar;
    [SerializeField] private Collider2D[] colliders2DParaDesativar;

    private bool jaEntrouNoPC;

    private void Start()
    {
        jaEntrouNoPC = false;

        if (cameraMenu != null) cameraMenu.Priority = 90;
        if (cameraPC != null) cameraPC.Priority = 50;
    }

    public void EntrarNoPC()
    {
        if (jaEntrouNoPC)
            return;

        jaEntrouNoPC = true;

        if (cameraMenu != null) cameraMenu.Priority = 50;
        if (cameraPC != null) cameraPC.Priority = 90;

        // Libera o raycast para os botões da UI
        foreach (var c in collidersParaDesativar)
            if (c != null) c.enabled = false;

        foreach (var c in colliders2DParaDesativar)
            if (c != null) c.enabled = false;

        if (pcButton != null)
            pcButton.AtivarCanvas();
    }
}