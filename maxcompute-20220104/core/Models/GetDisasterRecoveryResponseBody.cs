// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetDisasterRecoveryResponseBody : TeaModel {
        /// <summary>
        /// <para>The disaster recovery details of the specified project. This field is empty if no disaster recovery registration records exist.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetDisasterRecoveryResponseBodyData Data { get; set; }
        public class GetDisasterRecoveryResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The disaster recovery status of each zone. The key is the zone identifier, and the value is the status object of the zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;cn-hangzhou-h&quot;:{&quot;storageAzStatus&quot;:&quot;inuse&quot;,&quot;computeAzStatus&quot;:&quot;inuse&quot;}}</para>
            /// </summary>
            [NameInMap("azStatusDetail")]
            [Validation(Required=false)]
            public Dictionary<string, DataAzStatusDetailValue> AzStatusDetail { get; set; }

            /// <summary>
            /// <para>The creation time of the disaster recovery. This field is not returned by the current operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-04T08:00:00Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The volume of data stored in the project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1048576</para>
            /// </summary>
            [NameInMap("dataSize")]
            [Validation(Required=false)]
            public long? DataSize { get; set; }

            /// <summary>
            /// <para>The creation time of the disaster recovery registration for the project. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1735689600000</para>
            /// </summary>
            [NameInMap("drCreateTime")]
            [Validation(Required=false)]
            public long? DrCreateTime { get; set; }

            /// <summary>
            /// <para>The storage disaster recovery status of the project. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>preparing: Enabling.</description></item>
            /// <item><description>inuse: Enabled.</description></item>
            /// <item><description>shrinking: Disabling.</description></item>
            /// <item><description>normal: Restored to normal storage.</description></item>
            /// <item><description>failed: The status transition failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>inuse</para>
            /// </summary>
            [NameInMap("drStatus")]
            [Validation(Required=false)]
            public string DrStatus { get; set; }

            /// <summary>
            /// <para>This field is not returned by the current operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>Specifies whether disaster recovery is enabled for compute resources.</para>
            /// </summary>
            [NameInMap("isComputeDr")]
            [Validation(Required=false)]
            public bool? IsComputeDr { get; set; }

            /// <summary>
            /// <para>Specifies whether disaster recovery is enabled for resources.</para>
            /// </summary>
            [NameInMap("isResourceDr")]
            [Validation(Required=false)]
            public bool? IsResourceDr { get; set; }

            /// <summary>
            /// <para>The time when the default compute quota of the project was last switched to another zone. The value is a UNIX timestamp in milliseconds. This field is empty if no switchover time is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1735776000000</para>
            /// </summary>
            [NameInMap("lastSwitchTime")]
            [Validation(Required=false)]
            public long? LastSwitchTime { get; set; }

            /// <summary>
            /// <para>The name of the project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo_project</para>
            /// </summary>
            [NameInMap("projectName")]
            [Validation(Required=false)]
            public string ProjectName { get; set; }

            /// <summary>
            /// <para>The quota name. This field is not returned by the current operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>quota-demo</para>
            /// </summary>
            [NameInMap("quotaNickname")]
            [Validation(Required=false)]
            public string QuotaNickname { get; set; }

            /// <summary>
            /// <para>The region. This field is not returned by the current operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The running status. This field is not returned by the current operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>inuse</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The number of tables recorded in the disaster recovery metadata.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("tableCnt")]
            [Validation(Required=false)]
            public long? TableCnt { get; set; }

        }

        /// <summary>
        /// <para>The error code. This field is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NO_PERMISSION</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This field is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Access denied.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code in the response body. This field is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4C10A9B2-301D-4D8F-A772-7EC99C000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
