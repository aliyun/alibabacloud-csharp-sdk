// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeGatewayModificationClassesResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code. A status code of 200 indicates that the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The description of the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FA8951CC-A534-425D-8705-F9A5CF9FD555</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        [NameInMap("TargetGatewayClasses")]
        [Validation(Required=false)]
        public DescribeGatewayModificationClassesResponseBodyTargetGatewayClasses TargetGatewayClasses { get; set; }
        public class DescribeGatewayModificationClassesResponseBodyTargetGatewayClasses : TeaModel {
            [NameInMap("TargetGatewayClass")]
            [Validation(Required=false)]
            public List<DescribeGatewayModificationClassesResponseBodyTargetGatewayClassesTargetGatewayClass> TargetGatewayClass { get; set; }
            public class DescribeGatewayModificationClassesResponseBodyTargetGatewayClassesTargetGatewayClass : TeaModel {
                [NameInMap("GatewayClass")]
                [Validation(Required=false)]
                public string GatewayClass { get; set; }

                [NameInMap("IsAvailable")]
                [Validation(Required=false)]
                public bool? IsAvailable { get; set; }

            }

        }

    }

}
