using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BrunoMikoski.TextJuicer;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CarouselClass : MonoBehaviour
{

    public Transform up;
    public Transform middle;
    public Transform down;
    public Transform ContentParent;
    
    private List<Transform> _content = new List<Transform>();
    public float Delay;
    public float Speed;
    public float MinScale;
    public float MaxScale;

    private Coroutine _coroutine;
    private int _current;
    private GameManager _manager;
    
    void Start()
    {
        _manager = FindObjectOfType<GameManager>(true);
        //Init(ContentParent);
        Hide();
    }

    public void Init(Transform contentParent)
    {
        gameObject.SetActive(true);
        if(_coroutine!=null)
            StopCoroutine(_coroutine);
        for (int i = 0; i < _content.Count; i++)
        {
            Destroy(_content[i].gameObject);
        }
        _content.Clear();
        List<HorizontalLayoutGroup> content = contentParent.GetComponentsInChildren<HorizontalLayoutGroup>(true).ToList();
        foreach (var layoutGroup in content)
        {
            
            Transform item = Instantiate(layoutGroup.gameObject, transform).transform;
            item.GetComponentInChildren<Image>(true).enabled = true;
            AnimTextClass animTextClass = item.GetComponentInChildren<AnimTextClass>(true);
            animTextClass.gameObject.SetActive(true);
            animTextClass.ChangeLanguage(_manager.CurrentLang);
            item.gameObject.SetActive(false);
            _content.Add(item); 
            
        }

        if (_content.Count == 3)
        {
            Transform item = Instantiate(_content[1].gameObject, transform).transform;
            item.gameObject.SetActive(false);
            _content.Add(item); 
        }

        _content[0].localScale = Vector3.one * MinScale;
        _content[0].position = up.position;
        _content[0].gameObject.SetActive(true);
        _content[1].localScale = Vector3.one * MaxScale;
        _content[1].position = middle.position;
        _content[1].gameObject.SetActive(true);
        _content[2].localScale = Vector3.one * MinScale;
        _content[2].position = down.position;
        _content[2].gameObject.SetActive(true);

        _coroutine = StartCoroutine(Move());
        _current = -1;
    }

    private void StartMove()
    {
        int c = _current;
        
        int k = c;
        _content[c].DOScale(Vector3.zero, Speed).OnComplete(()=>_content[k].gameObject.SetActive(false));
        c = AddCurrent(c);
        
        _content[c].DOScale(Vector3.one * MinScale, Speed);
        _content[c].DOMove(up.position, Speed);
        c = AddCurrent(c);
        
        _content[c].DOScale(Vector3.one * MaxScale, Speed);
        _content[c].DOMove(middle.position, Speed);
        c = AddCurrent(c);
        
        _content[c].gameObject.SetActive(true);
        _content[c].localScale = Vector3.zero;
        _content[c].DOScale(Vector3.one*MinScale, Speed);
        _content[c].position = down.position;
    }

    private int AddCurrent(int current)
    {
        int c = current+1;
        if (c >= _content.Count)
            c = 0;
        return c;
    }

    IEnumerator Move()
    {
        while (true)
        {
            yield return new WaitForSeconds(Delay);
            _current = AddCurrent(_current);
            StartMove();       
        }
    }

    public void Hide()
    {
        if(_coroutine!=null)
            StopCoroutine(_coroutine);
        gameObject.SetActive(false);
    }
}
