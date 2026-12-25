// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DescribeVswitchForIntranetSyntheticResponseBody : TeaModel {
        /// <summary>
        /// <para>The message returned by the API operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number of the query result. If <c>queryAll=true</c> and pagination information is returned, the value is 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page in a paged query. If <c>queryAll=true</c>, this value indicates the number of vSwitches returned in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>12A3B45C-D67E-48F9-A012-3456789BCD01</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The processing status returned by the API operation. A value of <c>true</c> indicates success, and a value of <c>false</c> indicates failure.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of vSwitches that meet the query conditions. If <c>queryAll=true</c>, this value indicates the number of vSwitches returned in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

        /// <summary>
        /// <para>The list of vSwitches that meet the query conditions. Each item includes the vSwitch ID, name, zone, and internal network probing availability status.</para>
        /// </summary>
        [NameInMap("vswitches")]
        [Validation(Required=false)]
        public List<DescribeVswitchForIntranetSyntheticResponseBodyVswitches> Vswitches { get; set; }
        public class DescribeVswitchForIntranetSyntheticResponseBodyVswitches : TeaModel {
            /// <summary>
            /// <para>Indicates whether the zone where the vSwitch resides supports internal network probing. A value of <c>true</c> indicates that internal network probing is supported, and a value of <c>false</c> indicates that internal network probing is not supported.</para>
            /// </summary>
            [NameInMap("available")]
            [Validation(Required=false)]
            public bool? Available { get; set; }

            /// <summary>
            /// <para>The ID of the vSwitch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vsw-25bcdxs7pv1****</para>
            /// </summary>
            [NameInMap("vswitchId")]
            [Validation(Required=false)]
            public string VswitchId { get; set; }

            /// <summary>
            /// <para>The name of the vSwitch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vSwitch</para>
            /// </summary>
            [NameInMap("vswitchName")]
            [Validation(Required=false)]
            public string VswitchName { get; set; }

            /// <summary>
            /// <para>The ID of the zone where the vSwitch resides.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-d</para>
            /// </summary>
            [NameInMap("zoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

    }

}
