// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeKBSyncLinksResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of synchronization links.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<DescribeKBSyncLinksResponseBodyItems> Items { get; set; }
        public class DescribeKBSyncLinksResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The client identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cli_xxxxxxbe8</para>
            /// </summary>
            [NameInMap("ClientId")]
            [Validation(Required=false)]
            public string ClientId { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// <para>The time follows the ISO 8601 standard in UTC (format: YYYY-MM-DDTHH:mm:ssZ).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-11T09:55:19Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The description of the synchronization link.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testDesc</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The source channel of the synchronization link.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FEISHU</para>
            /// </summary>
            [NameInMap("ImPlatform")]
            [Validation(Required=false)]
            public string ImPlatform { get; set; }

            /// <summary>
            /// <para>The ID of the synchronization link.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pkbl-xxxxx</para>
            /// </summary>
            [NameInMap("LinkId")]
            [Validation(Required=false)]
            public string LinkId { get; set; }

            /// <summary>
            /// <para>The name of the synchronization link.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testName</para>
            /// </summary>
            [NameInMap("LinkName")]
            [Validation(Required=false)]
            public string LinkName { get; set; }

            /// <summary>
            /// <para>The address of the synchronization source directory.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.feishu.cn/wiki/space/xxxxxx">https://example.feishu.cn/wiki/space/xxxxxx</a></para>
            /// </summary>
            [NameInMap("SourceDir")]
            [Validation(Required=false)]
            public string SourceDir { get; set; }

            /// <summary>
            /// <para>The data source type. Valid values: OSS, DINGTALK, FEISHU, SHAREPOINT, and DINGTALK_MINUTES. DINGTALK_MINUTES indicates an independent source for DingTalk AI Minutes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DINGTALK_MINUTES</para>
            /// </summary>
            [NameInMap("SourceType")]
            [Validation(Required=false)]
            public string SourceType { get; set; }

            /// <summary>
            /// <para>The synchronization interval. Unit: minutes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("SyncIntervalMinutes")]
            [Validation(Required=false)]
            public int? SyncIntervalMinutes { get; set; }

            /// <summary>
            /// <para>The synchronization status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CREATING</description></item>
            /// <item><description>RUNNING</description></item>
            /// <item><description>PAUSED</description></item>
            /// <item><description>DELETING</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("SyncStatus")]
            [Validation(Required=false)]
            public string SyncStatus { get; set; }

        }

        /// <summary>
        /// <para>The current page number of the returned results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page in the current returned results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EB07CFF0-D8A4-5C76-AED7-D00E26FC2***</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of synchronization links that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalRecordCount")]
        [Validation(Required=false)]
        public int? TotalRecordCount { get; set; }

    }

}
