using UnityEngine;
using UnityEngine.UI;

// A hollow capsule following the option artwork, without a fill or shadow.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class LightQuestSelectionStroke : MaskableGraphic
{
    public float thickness=5f;
    protected override void OnPopulateMesh(VertexHelper mesh) {
        mesh.Clear();Rect rect=rectTransform.rect;
        float outerRadius=Mathf.Min(rect.width,rect.height)*.5f;
        float stroke=Mathf.Clamp(thickness,1f,outerRadius);
        float innerRadius=Mathf.Max(0,outerRadius-stroke);
        Vector2 left=new Vector2(rect.xMin+outerRadius,rect.center.y);
        Vector2 right=new Vector2(rect.xMax-outerRadius,rect.center.y);
        const int halfSegments=24;int count=(halfSegments+1)*2;
        for(int i=0;i<count;i++) {
            bool rightHalf=i<=halfSegments;int index=rightHalf?i:i-halfSegments-1;
            float angle=(rightHalf?-90f:90f)+180f*index/halfSegments;
            Vector2 direction=new Vector2(Mathf.Cos(angle*Mathf.Deg2Rad),Mathf.Sin(angle*Mathf.Deg2Rad));
            Vector2 center=rightHalf?right:left;
            var vertex=UIVertex.simpleVert;vertex.color=color;
            vertex.position=center+direction*outerRadius;mesh.AddVert(vertex);
            vertex.position=center+direction*innerRadius;mesh.AddVert(vertex);
        }
        for(int i=0;i<count;i++) {int next=(i+1)%count;mesh.AddTriangle(i*2,next*2,i*2+1);mesh.AddTriangle(next*2,next*2+1,i*2+1);}
    }
}
