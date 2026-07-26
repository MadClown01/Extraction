using UnityEngine;
using Models;
using Presenters;
using Views;

public class GameSceneBootstrapper : MonoBehaviour
{
	// Views
	[SerializeField] private GridView gridView;

	// Presenters
	private GridPresenter gridPresenter;

	private void Awake()
	{
		var gridModel = new GridModel(100, 100);
		gridPresenter = new GridPresenter(gridModel, gridView);
	}

	private void OnDestroy()
	{
		//gridPresenter.Dispose();
	}
}
