// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetEntityPortraitGraphResponseBody : TeaModel {
        /// <summary>
        /// <para>The edges between facts. These edges connect only the nodes returned in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;id&quot;:&quot;edge_01&quot;,&quot;source&quot;:&quot;mem_01&quot;,&quot;target&quot;:&quot;mem_02&quot;,&quot;linkType&quot;:&quot;semantic&quot;,&quot;weight&quot;:0.8,&quot;entityName&quot;:&quot;nodepool&quot;}]</para>
        /// </summary>
        [NameInMap("edges")]
        [Validation(Required=false)]
        public List<GetEntityPortraitGraphResponseBodyEdges> Edges { get; set; }
        public class GetEntityPortraitGraphResponseBodyEdges : TeaModel {
            /// <summary>
            /// <para>The name of the entity on the relationship.</para>
            /// 
            /// <b>Example:</b>
            /// <para>nodepool</para>
            /// </summary>
            [NameInMap("entityName")]
            [Validation(Required=false)]
            public string EntityName { get; set; }

            /// <summary>
            /// <para>The edge ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>edge_01</para>
            /// </summary>
            [NameInMap("id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The relationship type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>semantic</para>
            /// </summary>
            [NameInMap("linkType")]
            [Validation(Required=false)]
            public string LinkType { get; set; }

            /// <summary>
            /// <para>The source node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mem_01</para>
            /// </summary>
            [NameInMap("source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The target node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mem_02</para>
            /// </summary>
            [NameInMap("target")]
            [Validation(Required=false)]
            public string Target { get; set; }

            /// <summary>
            /// <para>The relationship weight.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.8</para>
            /// </summary>
            [NameInMap("weight")]
            [Validation(Required=false)]
            public double? Weight { get; set; }

        }

        /// <summary>
        /// <para>The actual maximum number of nodes returned in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>The fact nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;id&quot;:&quot;mem_01&quot;,&quot;label&quot;:&quot;world&quot;,&quot;text&quot;:&quot;The node pool uses pay-as-you-go elastic nodes.&quot;,&quot;factType&quot;:&quot;world&quot;,&quot;context&quot;:&quot;The node pool uses pay-as-you-go elastic nodes.&quot;,&quot;entities&quot;:&quot;nodepool&quot;,&quot;tags&quot;:[&quot;infrastructure&quot;],&quot;occurredStart&quot;:&quot;2026-12-01T06:00:00Z&quot;,&quot;mentionedAt&quot;:&quot;2026-12-01T06:00:00Z&quot;}]</para>
        /// </summary>
        [NameInMap("nodes")]
        [Validation(Required=false)]
        public List<GetEntityPortraitGraphResponseBodyNodes> Nodes { get; set; }
        public class GetEntityPortraitGraphResponseBodyNodes : TeaModel {
            /// <summary>
            /// <para>The context.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The node pool uses pay-as-you-go elastic nodes</para>
            /// </summary>
            [NameInMap("context")]
            [Validation(Required=false)]
            public string Context { get; set; }

            /// <summary>
            /// <para>The time when the fact was written in the ISO 8601 UTC format (YYYY-MM-DDTHH:mm:ssZ). This value is null if the write time is not available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T06:00:00Z</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The entities.</para>
            /// 
            /// <b>Example:</b>
            /// <para>nodepool</para>
            /// </summary>
            [NameInMap("entities")]
            [Validation(Required=false)]
            public string Entities { get; set; }

            /// <summary>
            /// <para>The event date of the fact in the YYYY-MM-DD HH:mm format. This value is null if the event date is not available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01 06:00</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("eventDate")]
            [Validation(Required=false)]
            public string EventDate { get; set; }

            /// <summary>
            /// <para>The fact type. This value is null if the node does not have a type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>world</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("factType")]
            [Validation(Required=false)]
            public string FactType { get; set; }

            /// <summary>
            /// <para>The node ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mem_01</para>
            /// </summary>
            [NameInMap("id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The node label.</para>
            /// 
            /// <b>Example:</b>
            /// <para>world</para>
            /// </summary>
            [NameInMap("label")]
            [Validation(Required=false)]
            public string Label { get; set; }

            /// <summary>
            /// <para>The time when the fact was mentioned. This value is null if the mention time is not available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T06:00:00Z</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("mentionedAt")]
            [Validation(Required=false)]
            public string MentionedAt { get; set; }

            /// <summary>
            /// <para>The time when the fact occurrence ended. This value is null if the end time is not available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T08:00:00Z</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("occurredEnd")]
            [Validation(Required=false)]
            public string OccurredEnd { get; set; }

            /// <summary>
            /// <para>The time when the fact occurred. This value is null if the occurrence time is not available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T06:00:00Z</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("occurredStart")]
            [Validation(Required=false)]
            public string OccurredStart { get; set; }

            /// <summary>
            /// <para>The tags.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;infrastructure&quot;]</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public List<string> Tags { get; set; }

            /// <summary>
            /// <para>The fact text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The node pool uses pay-as-you-go elastic nodes</para>
            /// </summary>
            [NameInMap("text")]
            [Validation(Required=false)]
            public string Text { get; set; }

        }

        /// <summary>
        /// <para>The total number of facts that match the filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

        /// <summary>
        /// <para>The workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod-cn-beijing</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
