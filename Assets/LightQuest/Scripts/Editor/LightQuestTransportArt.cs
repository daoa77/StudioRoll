using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

// One upright proportional icon per trigger square, matching the user's example.
public static class LightQuestTransportArt
{
    const string Root="Assets/LightQuest/Art/Aset_Ular_Tangga/";
    public static void Create(RectTransform board,string file,int low,int high,bool snake) {
        int cell=snake?high:low;
        var root=Rect(board,file+"_"+low+"_"+high,Vector2.zero,board.sizeDelta,new Vector2(0,1));
        int textureWidth,textureHeight;
        string source=snake?file:"Tangga_01";
        Rect crop=MainFigureBounds(Root+source+".png",out textureWidth,out textureHeight);
        float width=crop.width*textureWidth,height=crop.height*textureHeight;
        float cellWidth=LightQuestBoardRules.CellWidth(cell)*board.sizeDelta.x;
        float cellHeight=LightQuestBoardRules.CellHeight(cell)*board.sizeDelta.y;
        float scale=Mathf.Min(cellWidth*.74f/width,cellHeight*.56f/height);
        Vector2 point=new Vector2(LightQuestBoardRules.CellX(cell)*board.sizeDelta.x,-LightQuestBoardRules.CellArtY(cell)*board.sizeDelta.y);
        var raw=Rect(root,"Artwork_Proportional",point,new Vector2(width*scale,height*scale),new Vector2(.5f,.5f)).gameObject.AddComponent<RawImage>();
        raw.texture=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+source+".png");raw.uvRect=crop;raw.raycastTarget=false;
        raw.rectTransform.localRotation=Quaternion.identity;
    }
    static RectTransform Rect(Transform parent,string name,Vector2 point,Vector2 size,Vector2 pivot) {
        var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();rect.SetParent(parent,false);
        rect.anchorMin=rect.anchorMax=new Vector2(0,1);rect.pivot=pivot;rect.anchoredPosition=point;rect.sizeDelta=size;return rect;
    }
    public static Rect MainFigureBounds(string file,out int width,out int height,byte alphaThreshold=24) {
        var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
        try {
            if(!texture.LoadImage(File.ReadAllBytes(file))) throw new Exception("Tidak dapat membaca "+file);
            width=texture.width;height=texture.height;Color32[] pixels=texture.GetPixels32();
            var visited=new bool[pixels.Length];var queue=new int[pixels.Length];
            int bestCount=0,bestLeft=0,bestRight=width-1,bestBottom=0,bestTop=height-1;
            for(int start=0;start<pixels.Length;start++) {
                if(visited[start] || pixels[start].a<alphaThreshold) continue;
                int read=0,write=1,left=width,right=0,bottom=height,top=0;queue[0]=start;visited[start]=true;
                while(read<write) {
                    int current=queue[read++],x=current%width,y=current/width;
                    left=Math.Min(left,x);right=Math.Max(right,x);bottom=Math.Min(bottom,y);top=Math.Max(top,y);
                    if(x>0) Visit(current-1,pixels,visited,queue,ref write,alphaThreshold);
                    if(x+1<width) Visit(current+1,pixels,visited,queue,ref write,alphaThreshold);
                    if(y>0) Visit(current-width,pixels,visited,queue,ref write,alphaThreshold);
                    if(y+1<height) Visit(current+width,pixels,visited,queue,ref write,alphaThreshold);
                }
                if(write>bestCount) {bestCount=write;bestLeft=left;bestRight=right;bestBottom=bottom;bestTop=top;}
            }
            // Keep a tiny antialiasing margin around the main connected figure.
            bestLeft=Math.Max(0,bestLeft-2);bestRight=Math.Min(width-1,bestRight+2);
            bestBottom=Math.Max(0,bestBottom-2);bestTop=Math.Min(height-1,bestTop+2);
            return new Rect(bestLeft/(float)width,bestBottom/(float)height,(bestRight-bestLeft+1)/(float)width,(bestTop-bestBottom+1)/(float)height);
        } finally {UnityEngine.Object.DestroyImmediate(texture);}
    }
    static void Visit(int index,Color32[] pixels,bool[] visited,int[] queue,ref int count,byte alphaThreshold) {
        if(visited[index] || pixels[index].a<alphaThreshold) return;visited[index]=true;queue[count++]=index;
    }
}
