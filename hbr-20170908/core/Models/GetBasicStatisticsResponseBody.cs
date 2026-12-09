// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class GetBasicStatisticsResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The backup statistics across all regions.</para>
        /// </summary>
        [NameInMap("GlobalStatistics")]
        [Validation(Required=false)]
        public GetBasicStatisticsResponseBodyGlobalStatistics GlobalStatistics { get; set; }
        public class GetBasicStatisticsResponseBodyGlobalStatistics : TeaModel {
            /// <summary>
            /// <para>The size of backed-up data. Unit: bytes.</para>
            /// <list type="bullet">
            /// <item><description>If SourceType is set to ECS_FILE, this parameter indicates the capacity of backed-up cloud disks.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>42949672960</para>
            /// </summary>
            [NameInMap("ProtectedDataSize")]
            [Validation(Required=false)]
            public long? ProtectedDataSize { get; set; }

            /// <summary>
            /// <para>The backup resource count.</para>
            /// <list type="bullet">
            /// <item><description>If SourceType is set to ECS_FILE, this parameter indicates the number of backup ECS instances.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("ProtectedResourceCount")]
            [Validation(Required=false)]
            public int? ProtectedResourceCount { get; set; }

        }

        /// <summary>
        /// <para>The return message. successful is returned if the request is successful. If an error occurs, the corresponding error message is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The backup statistics for each region.</para>
        /// </summary>
        [NameInMap("RegionStatistics")]
        [Validation(Required=false)]
        public List<GetBasicStatisticsResponseBodyRegionStatistics> RegionStatistics { get; set; }
        public class GetBasicStatisticsResponseBodyRegionStatistics : TeaModel {
            /// <summary>
            /// <para>The size of backed-up data. Unit: bytes.</para>
            /// <list type="bullet">
            /// <item><description>If SourceType is set to ECS_FILE, this parameter indicates the capacity of backed-up cloud disks.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>42949672960</para>
            /// </summary>
            [NameInMap("ProtectedDataSize")]
            [Validation(Required=false)]
            public long? ProtectedDataSize { get; set; }

            /// <summary>
            /// <para>The backup resource count.</para>
            /// <list type="bullet">
            /// <item><description>If SourceType is set to ECS_FILE, this parameter indicates the number of backup ECS instances.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("ProtectedResourceCount")]
            [Validation(Required=false)]
            public int? ProtectedResourceCount { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shenzhen</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EB526A5D-1FE2-51C1-B790-1732C1DBA969</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The backup type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ECS_FILE</b>: ECS file backup.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ECS_FILE</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// <list type="bullet">
        /// <item><description>true: The request is successful.</description></item>
        /// <item><description>false: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
