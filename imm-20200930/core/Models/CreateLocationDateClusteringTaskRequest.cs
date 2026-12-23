// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class CreateLocationDateClusteringTaskRequest : TeaModel {
        /// <summary>
        /// <para>The name of the dataset. For more information about how to obtain the dataset name, see <a href="https://help.aliyun.com/document_detail/478160.html">Create a dataset</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-dataset</para>
        /// </summary>
        [NameInMap("DatasetName")]
        [Validation(Required=false)]
        public string DatasetName { get; set; }

        /// <summary>
        /// <para>The date clustering settings.</para>
        /// <remarks>
        /// <para>Notice: Adjusting these settings also affects existing spatiotemporal clusters in your dataset.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("DateOptions")]
        [Validation(Required=false)]
        public CreateLocationDateClusteringTaskRequestDateOptions DateOptions { get; set; }
        public class CreateLocationDateClusteringTaskRequestDateOptions : TeaModel {
            /// <summary>
            /// <para>The maximum allowed interval in days within a single spatiotemporal cluster. Valid values: 0 to 99999.</para>
            /// <para>For example, a user has photos taken on March 4 to 5 and March 7, but no photos on March 6. If you assume that March 4 to 7 should belong to the same trip, set this field to 1. This allows a 1-day gap such as March 6 to be classified into the same spatiotemporal cluster.</para>
            /// <para>Recommended values: 0 to 3.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("GapDays")]
            [Validation(Required=false)]
            public long? GapDays { get; set; }

            /// <summary>
            /// <para>The maximum number of days contained in a single spatiotemporal cluster. Valid values: 1 to 99999. Clusters with more days than this value are not detected or stored.</para>
            /// <para>For example, if a user takes photos in a place for more than 15 consecutive days, the place is likely a residence rather than a travel destination. If you do not want this period and location to be included in the spatiotemporal clusters, set this parameter to 15.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>15</para>
            /// </summary>
            [NameInMap("MaxDays")]
            [Validation(Required=false)]
            public long? MaxDays { get; set; }

            /// <summary>
            /// <para>The minimum number of days contained in a single spatiotemporal cluster. Valid values: 1 to 99999. Clusters with fewer days than this value are not detected or stored.</para>
            /// <para>For example, if you do not want the generated clusters to include one-day trips, set this parameter to 2.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("MinDays")]
            [Validation(Required=false)]
            public long? MinDays { get; set; }

        }

        /// <summary>
        /// <para>The location clustering settings.</para>
        /// <remarks>
        /// <para>Notice: Adjusting these settings also affects existing spatiotemporal clusters in your dataset.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("LocationOptions")]
        [Validation(Required=false)]
        public CreateLocationDateClusteringTaskRequestLocationOptions LocationOptions { get; set; }
        public class CreateLocationDateClusteringTaskRequestLocationOptions : TeaModel {
            /// <summary>
            /// <para>The list of administrative levels for clustering. Multiple values are supported.</para>
            /// <para>For example, a user uploads photos taken in Hangzhou from March 3 to March 5 and photos taken in Jiaxing from March 6 to March 8. If this parameter is set to <c>[&quot;city&quot;, &quot;province&quot;]</c>, the generated spatiotemporal clusters include:</para>
            /// <list type="bullet">
            /// <item><description>March 3 to March 5, Hangzhou</description></item>
            /// <item><description>March 6 to March 8, Jiaxing</description></item>
            /// <item><description>March 3 to March 8, Zhejiang</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("LocationDateClusterLevels")]
            [Validation(Required=false)]
            public List<string> LocationDateClusterLevels { get; set; }

        }

        /// <summary>
        /// <para>The message notification configuration. For more information, see Notification. For more information about the format of asynchronous notification messages, see <a href="https://help.aliyun.com/document_detail/2743997.html">Asynchronous notification message format</a>.</para>
        /// </summary>
        [NameInMap("Notification")]
        [Validation(Required=false)]
        public Notification Notification { get; set; }

        /// <summary>
        /// <para>The name of the project. For more information about how to obtain the project name, see <a href="https://help.aliyun.com/document_detail/478153.html">Create a project</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-project</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The custom tags used to search for and filter asynchronous tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;User&quot;: &quot;Jane&quot;
        /// }</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public Dictionary<string, object> Tags { get; set; }

        /// <summary>
        /// <para>The custom user information. This information is returned in asynchronous message notifications to help you associate and process message notifications in your system. The maximum length is 2,048 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-data</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
