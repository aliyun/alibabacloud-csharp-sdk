// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class DescribeEIURangeResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of elastic I/O resource quantities.</para>
        /// </summary>
        [NameInMap("EIUInfo")]
        [Validation(Required=false)]
        public DescribeEIURangeResponseBodyEIUInfo EIUInfo { get; set; }
        public class DescribeEIURangeResponseBodyEIUInfo : TeaModel {
            /// <summary>
            /// <para>Reserved parameter. Not applicable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>none</para>
            /// </summary>
            [NameInMap("DefaultReservedNodeSize")]
            [Validation(Required=false)]
            public string DefaultReservedNodeSize { get; set; }

            /// <summary>
            /// <para>The recommended elastic I/O resource count.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("DefaultValue")]
            [Validation(Required=false)]
            public string DefaultValue { get; set; }

            /// <summary>
            /// <para>The list of valid ranges for the elastic I/O resource count.</para>
            /// </summary>
            [NameInMap("EIURange")]
            [Validation(Required=false)]
            public List<long?> EIURange { get; set; }

            /// <summary>
            /// <para>Reserved parameter. Not applicable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>none</para>
            /// </summary>
            [NameInMap("MaxValue")]
            [Validation(Required=false)]
            public string MaxValue { get; set; }

            /// <summary>
            /// <para>Reserved parameter. Not applicable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>none</para>
            /// </summary>
            [NameInMap("MinValue")]
            [Validation(Required=false)]
            public string MinValue { get; set; }

            /// <summary>
            /// <para>Reserved parameter. Not applicable.</para>
            /// </summary>
            [NameInMap("ReservedNodeSizeRange")]
            [Validation(Required=false)]
            public List<string> ReservedNodeSizeRange { get; set; }

            /// <summary>
            /// <para>Reserved parameter. Not applicable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>none</para>
            /// </summary>
            [NameInMap("Step")]
            [Validation(Required=false)]
            public string Step { get; set; }

            /// <summary>
            /// <para>Reserved parameter. Not applicable.</para>
            /// </summary>
            [NameInMap("StorageResourceRange")]
            [Validation(Required=false)]
            public List<string> StorageResourceRange { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D65A809F-34CE-4550-9BC1-0ED21ET****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
