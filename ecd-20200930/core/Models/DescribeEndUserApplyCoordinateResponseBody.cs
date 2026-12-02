// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class DescribeEndUserApplyCoordinateResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of remote assistance requests from desktop users.</para>
        /// </summary>
        [NameInMap("DesktopApplyCoordinateModels")]
        [Validation(Required=false)]
        public List<DescribeEndUserApplyCoordinateResponseBodyDesktopApplyCoordinateModels> DesktopApplyCoordinateModels { get; set; }
        public class DescribeEndUserApplyCoordinateResponseBodyDesktopApplyCoordinateModels : TeaModel {
            /// <summary>
            /// <para>The time when the desktop user requested administrator assistance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1678794261000</para>
            /// </summary>
            [NameInMap("ApplyCoordinateTime")]
            [Validation(Required=false)]
            public long? ApplyCoordinateTime { get; set; }

            /// <summary>
            /// <para>The ID of the cloud desktop.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecd-0q4zkk8c4fn2ivvu9</para>
            /// </summary>
            [NameInMap("DesktopId")]
            [Validation(Required=false)]
            public string DesktopId { get; set; }

            /// <summary>
            /// <para>The ID of the end user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Alice</para>
            /// </summary>
            [NameInMap("EndUserId")]
            [Validation(Required=false)]
            public string EndUserId { get; set; }

        }

        /// <summary>
        /// <para>The list of remote assistance requests from desktop group users.</para>
        /// </summary>
        [NameInMap("DesktopGroupApplyCoordinateModels")]
        [Validation(Required=false)]
        public List<DescribeEndUserApplyCoordinateResponseBodyDesktopGroupApplyCoordinateModels> DesktopGroupApplyCoordinateModels { get; set; }
        public class DescribeEndUserApplyCoordinateResponseBodyDesktopGroupApplyCoordinateModels : TeaModel {
            /// <summary>
            /// <para>The time when the desktop group user requested administrator assistance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1678794261000</para>
            /// </summary>
            [NameInMap("ApplyCoordinateTime")]
            [Validation(Required=false)]
            public long? ApplyCoordinateTime { get; set; }

            /// <summary>
            /// <para>The ID of the cloud desktop.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecd-4gb23xig4bg5smuyd</para>
            /// </summary>
            [NameInMap("DesktopId")]
            [Validation(Required=false)]
            public string DesktopId { get; set; }

            /// <summary>
            /// <para>The ID of the end user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Alice</para>
            /// </summary>
            [NameInMap("EndUserId")]
            [Validation(Required=false)]
            public string EndUserId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>062B1439-709A-580E-85DF-CE97A1560565</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
