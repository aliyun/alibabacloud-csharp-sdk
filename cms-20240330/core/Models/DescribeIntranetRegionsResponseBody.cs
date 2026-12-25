// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DescribeIntranetRegionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The result message of the region query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The list of regions that support internal network probing.</para>
        /// </summary>
        [NameInMap("regions")]
        [Validation(Required=false)]
        public List<DescribeIntranetRegionsResponseBodyRegions> Regions { get; set; }
        public class DescribeIntranetRegionsResponseBodyRegions : TeaModel {
            /// <summary>
            /// <para>The display name of the region, which is the configured Chinese name for the region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>柔佛州</para>
            /// </summary>
            [NameInMap("regionCN")]
            [Validation(Required=false)]
            public string RegionCN { get; set; }

            /// <summary>
            /// <para>The ID of the region that supports internal network probing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ap-southeast-8</para>
            /// </summary>
            [NameInMap("regionEN")]
            [Validation(Required=false)]
            public string RegionEN { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>12A3B4C5-6789-4D0E-9ABC-12DE3F456A7B</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the region query is successful. A value of <c>true</c> indicates success, and <c>false</c> indicates failure.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
