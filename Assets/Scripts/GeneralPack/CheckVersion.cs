using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Google.Play.AppUpdate;
using Google.Play.Common;

////////////////////////////////////////////////////////////////
//インストールしているアプリとGooglePlayにアップされているアプリのバージョンを比較し//
//バージョンが古い場合は、アプリページに誘導する                          //
////////////////////////////////////////////////////////////////
public class CheckVersion : MonoBehaviour
{

	[SerializeField] string storeURL;       //ストアURL

	AppUpdateManager appUpdateManager;      //アプリアップデートマネージャー
	AppUpdateInfo appUpdateInfo;            //アプリアップデート情報

    // Start is called before the first frame update
    void Start()
    {
    	#if UNITY_ANDROID && !UNITY_EDITOR
        	
    		appUpdateManager = new AppUpdateManager();

    		StartCoroutine(CheckAppUpdate());

    	#endif

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //////////////////////////////////////////////////////////////
    //インストールしているアプリとGooglePlayにアップされているアプリのバージョンを比較し
    //最新のアプリが存在し、かつ自アプリのバージョンが古い場合、GooglePlayストアへ移行する
    //引数:無し
    //返値:無し
    //////////////////////////////////////////////////////////////
    IEnumerator CheckAppUpdate(){

    	PlayAsyncOperation<AppUpdateInfo, AppUpdateErrorCode> appUpdateOpe = appUpdateManager.GetAppUpdateInfo();

    	yield return appUpdateOpe;

    	//アップデート情報の有無判定
    	if(appUpdateOpe.IsSuccessful){
    		
    		var appUpdateResult = appUpdateOpe.GetResult();					//アップデート情報の内容
    		int availableVersion = appUpdateResult.AvailableVersionCode;    //アップデート可能アプリのバージョン
    		int myAppBundleVersion = GetMyAppBundleVersion();				//インストールしているアプリのバージョン
    		
    		Debug.Log("appUpdateResult" + appUpdateResult);
    		Debug.Log("AvailableVersion" + appUpdateResult.AvailableVersionCode);
    		Debug.Log("GetMyAppVersionCode" + GetMyAppBundleVersion());

    		//自アプリのバージョンがアップデート可能バージョンより低い場合
    		if(myAppBundleVersion < availableVersion){

				Debug.Log("AvailableNewBundleVersion found");
    			Application.OpenURL(storeURL);

    		}

    	}else{

    		Debug.Log("appUpdateOpe Error");

    	}

    }

    ///////////////////////////////////////////////////////////
    //インストールしているアプリのバージョンを返します
    //引数:無し
    //返値:appPackInfo.Get<int>("versionCode") アプリのバンドルバージョンコード
    ///////////////////////////////////////////////////////////
    public static int GetMyAppBundleVersion(){

    	using(var appPackInfo = GetPackageInfo()){

    		return appPackInfo.Get<int>("versionCode");

    	}

    }

    ///////////////////////////////////////////////////////////
    //アプリのパッケージ情報を取得します
    //引数:無し
    //返値:packageManager.Call<AndroidJavaObject>.. パッケージ情報
    ///////////////////////////////////////////////////////////
    static AndroidJavaObject GetPackageInfo(){

    	using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
        using (var context = currentActivity.Call<AndroidJavaObject>("getApplicationContext"))
        using (var packageManager = context.Call<AndroidJavaObject>("getPackageManager"))
        using (var packageManagerClass = new AndroidJavaClass("android.content.pm.PackageManager")) {
            string packageName = context.Call<string>("getPackageName");
            int activities = packageManagerClass.GetStatic<int>("GET_ACTIVITIES");
            return packageManager.Call<AndroidJavaObject>("getPackageInfo", packageName, activities);
        }
    }

}
