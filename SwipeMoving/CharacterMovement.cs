using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    Dictionary<string, Vector2> ninePossiblePositions = new Dictionary<string, Vector2>()
    {
        { "11", new Vector2(-2f, 2f) },
        { "12", new Vector2(0, 2) },
        { "13", new Vector2(2f, 2f) },
        { "21", new Vector2(-2, 0) },
        { "22", new Vector2(0, 0) },
        { "23", new Vector2(2, 0) },
        { "31", new Vector2(-2f,  -2f) },
        { "32", new Vector2(0, -2) },
        { "33", new Vector2(2f, -2f) }
    };

    private bool[,] movementMatrix =
    {
        {false, false, false, false, false},
        {false, true,  true,  true,  false},
        {false, true,  true,  true,  false},
        {false, true,  true,  true,  false},
        {false, false, false, false, false}
    };

    private bool needToMove;

    private Vector3 startPosition, targetPosition;

    [SerializeField] private static float movingTime = 0.2f;
    private float timer;

    [SerializeField] private int index;
    [SerializeField] private int positionIndex;

    [SerializeField] private int matrixRowIndex;
    [SerializeField] private int matrixColumnIndex;

    ZRotationAnim zRotAnim;

    private void Start()
    {
        needToMove = false;
        timer = 0;
        startPosition = transform.position;
        positionIndex = -1;
        matrixRowIndex = 2;
        matrixColumnIndex = 2;
        zRotAnim = GetComponent<ZRotationAnim>();
    }

    private void FixedUpdate()
    {
        if(needToMove)
        {
            float t = timer / movingTime;

            t = Mathf.SmoothStep(0, 1, t);

            transform.position = Vector3.Lerp(startPosition, targetPosition, t);

            timer += Time.fixedDeltaTime;

            if(timer >= movingTime)
            {
                transform.position = targetPosition;

                targetPosition = startPosition;
                startPosition = transform.position;

                needToMove = false;
            }
        }
    }

    public void FindSector(Vector2 direction)
    {
        if (needToMove)
            return;

        // angle 0 is down by Y
        float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
        if (angle < 0)
            angle += 360;

        const float sector = 45f;
        index = Mathf.FloorToInt((angle + sector * 0.5f) / sector) % 8;

        positionIndex = index;

        if (IsPossibleToMove())
        {
            targetPosition = NewTargetPosition();

            if(targetPosition == Vector3.zero)
                positionIndex = -1;

            needToMove = true;
            StopAllCoroutines();
            StartCoroutine(WaitToMoveBack());
            timer = 0;
        }
        else
        {
            zRotAnim.StartRotation();
        }
    }

    private bool IsPossibleToMove()
    {
        bool answer;

        int startRow = matrixRowIndex;
        int startColumn = matrixColumnIndex;

        switch (index)
        {
            case 0:
                matrixRowIndex++;

                break;
            case 1:
                matrixRowIndex++;
                matrixColumnIndex--;
                break;
            case 2:

                matrixColumnIndex--;
                break;
            case 3:
                matrixRowIndex--;
                matrixColumnIndex--;
                break;
            case 4:
                matrixRowIndex--;

                break;
            case 5:
                matrixRowIndex--;
                matrixColumnIndex++;
                break;
            case 6:

                matrixColumnIndex++;
                break;
            case 7:
                matrixRowIndex++;
                matrixColumnIndex++;
                break;
            default:
                break;
        }

        if (movementMatrix[matrixRowIndex, matrixColumnIndex])
            return true;
        else
        {
            answer = false;
            matrixRowIndex = startRow;
            matrixColumnIndex = startColumn;
        }


        return answer;
    }

    private Vector3 NewTargetPosition()
    {
        string cellNumber = $"{matrixRowIndex}{matrixColumnIndex}";

        return ninePossiblePositions[cellNumber]; ;
    }

    IEnumerator WaitToMoveBack()
    {
        yield return new WaitForSeconds(1.2f);
        needToMove = true;
        targetPosition = Vector3.zero;
        timer = 0;
        matrixRowIndex = 2;
        matrixColumnIndex = 2;
    }
}
