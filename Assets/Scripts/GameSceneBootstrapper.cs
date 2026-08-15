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
		var gridModel = new GridModel();
		var gridPopulator = new GridPopulator(gridModel, 10, 10);
		gridPresenter = new GridPresenter(gridModel, gridView);
	}

	private void OnDestroy()
	{
		//gridPresenter.Dispose();
	}
}
