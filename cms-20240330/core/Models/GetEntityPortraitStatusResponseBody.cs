// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetEntityPortraitStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The refresh status of each cognitive dimension.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;dimension&quot;:&quot;infrastructure&quot;,&quot;isStale&quot;:false,&quot;lastRefreshedAt&quot;:&quot;2026-12-01T06:00:00Z&quot;,&quot;lastRefreshFailedAt&quot;:null}]</para>
        /// </summary>
        [NameInMap("dimensions")]
        [Validation(Required=false)]
        public List<GetEntityPortraitStatusResponseBodyDimensions> Dimensions { get; set; }
        public class GetEntityPortraitStatusResponseBodyDimensions : TeaModel {
            /// <summary>
            /// <para>The dimension identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>infrastructure</para>
            /// </summary>
            [NameInMap("dimension")]
            [Validation(Required=false)]
            public string Dimension { get; set; }

            /// <summary>
            /// <para>Specifies whether the portrait is stale.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("isStale")]
            [Validation(Required=false)]
            public bool? IsStale { get; set; }

            /// <summary>
            /// <para>The time of the last refresh failure. The value is null if there are no failure records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T06:00:00Z</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("lastRefreshFailedAt")]
            [Validation(Required=false)]
            public string LastRefreshFailedAt { get; set; }

            /// <summary>
            /// <para>The time of the last refresh. The value is null if the portrait has not been refreshed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T06:00:00Z</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("lastRefreshedAt")]
            [Validation(Required=false)]
            public string LastRefreshedAt { get; set; }

        }

        /// <summary>
        /// <para>The number of failed operations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("failedOperations")]
        [Validation(Required=false)]
        public int? FailedOperations { get; set; }

        /// <summary>
        /// <para>Specifies whether a refresh failure alert exists.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("hasRefreshAlert")]
        [Validation(Required=false)]
        public bool? HasRefreshAlert { get; set; }

        /// <summary>
        /// <para>Specifies whether the portrait template is ready.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("initialized")]
        [Validation(Required=false)]
        public bool? Initialized { get; set; }

        /// <summary>
        /// <para>The number of portraits with paused refresh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("pausedMentalModels")]
        [Validation(Required=false)]
        public int? PausedMentalModels { get; set; }

        /// <summary>
        /// <para>The number of updates pending consolidation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("pendingConsolidation")]
        [Validation(Required=false)]
        public int? PendingConsolidation { get; set; }

        /// <summary>
        /// <para>The number of pending operations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("pendingOperations")]
        [Validation(Required=false)]
        public int? PendingOperations { get; set; }

        /// <summary>
        /// <para>The number of documents.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("totalDocuments")]
        [Validation(Required=false)]
        public int? TotalDocuments { get; set; }

        /// <summary>
        /// <para>The number of fact nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("totalNodes")]
        [Validation(Required=false)]
        public int? TotalNodes { get; set; }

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
