// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListAttackSurfacePathEventResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of attack surface path events. Each item corresponds to an attack path that ends at the specified asset.</para>
        /// </summary>
        [NameInMap("AttackSurfacePathEventList")]
        [Validation(Required=false)]
        public List<ListAttackSurfacePathEventResponseBodyAttackSurfacePathEventList> AttackSurfacePathEventList { get; set; }
        public class ListAttackSurfacePathEventResponseBodyAttackSurfacePathEventList : TeaModel {
            /// <summary>
            /// <para>The ID of the path event.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("EventId")]
            [Validation(Required=false)]
            public long? EventId { get; set; }

            /// <summary>
            /// <para>The time when the path was last discovered. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1742869699000</para>
            /// </summary>
            [NameInMap("LastTime")]
            [Validation(Required=false)]
            public long? LastTime { get; set; }

            /// <summary>
            /// <para>The length of the path, which is the number of nodes included in the path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("PathLength")]
            [Validation(Required=false)]
            public int? PathLength { get; set; }

            /// <summary>
            /// <para>The path name description. The readable text is returned in the language specified by Lang.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Internet Exposure attack path to expose</para>
            /// </summary>
            [NameInMap("PathNameDesc")]
            [Validation(Required=false)]
            public string PathNameDesc { get; set; }

            /// <summary>
            /// <para>The list of path type tags, which indicates the combination of attack techniques used in the path.</para>
            /// </summary>
            [NameInMap("PathType")]
            [Validation(Required=false)]
            public List<string> PathType { get; set; }

            /// <summary>
            /// <para>The list of path type descriptions, which corresponds to PathType one by one. The readable text is returned in the language specified by Lang.</para>
            /// </summary>
            [NameInMap("PathTypeDesc")]
            [Validation(Required=false)]
            public List<string> PathTypeDesc { get; set; }

            /// <summary>
            /// <para>The risk level of the path. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>high</b>: High risk. The score is not lower than the high-risk threshold, which is 80 by default.</description></item>
            /// <item><description><b>medium</b>: Medium risk. The score is not lower than the medium-risk threshold, which is 50 by default.</description></item>
            /// <item><description><b>low</b>: Low risk. The score is lower than the medium-risk threshold.
            /// The thresholds are configurable on the server side.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>high</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The total number of risks on the path, which is the sum of the number of risks at each node on the path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("RiskNodeCount")]
            [Validation(Required=false)]
            public int? RiskNodeCount { get; set; }

            /// <summary>
            /// <para>The security score of the path. A higher score indicates a higher risk. The score is calculated based on the weighted sum of the number of risk nodes, the number of sensitive assets, and the path length. The maximum score is 10, and the score is rounded to two decimal places. The weights are configurable on the server side. The risk level is determined by comparing this score with thresholds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6.72</para>
            /// </summary>
            [NameInMap("SecurityScore")]
            [Validation(Required=false)]
            public float? SecurityScore { get; set; }

        }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListAttackSurfacePathEventResponseBodyPageInfo PageInfo { get; set; }
        public class ListAttackSurfacePathEventResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries displayed on the current page during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The page number of the current page displayed during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of entries returned per page. Default value: 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of attack paths that end at the specified asset and meet the filter conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3956048F-9D73-5EDB-834B-4827BB48****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
