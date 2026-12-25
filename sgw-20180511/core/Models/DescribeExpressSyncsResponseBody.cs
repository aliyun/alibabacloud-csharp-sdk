// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeExpressSyncsResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code. A status code of 200 indicates that the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        [NameInMap("ExpressSyncs")]
        [Validation(Required=false)]
        public DescribeExpressSyncsResponseBodyExpressSyncs ExpressSyncs { get; set; }
        public class DescribeExpressSyncsResponseBodyExpressSyncs : TeaModel {
            [NameInMap("ExpressSync")]
            [Validation(Required=false)]
            public List<DescribeExpressSyncsResponseBodyExpressSyncsExpressSync> ExpressSync { get; set; }
            public class DescribeExpressSyncsResponseBodyExpressSyncsExpressSync : TeaModel {
                [NameInMap("BucketName")]
                [Validation(Required=false)]
                public string BucketName { get; set; }

                [NameInMap("BucketPrefix")]
                [Validation(Required=false)]
                public string BucketPrefix { get; set; }

                [NameInMap("BucketRegion")]
                [Validation(Required=false)]
                public string BucketRegion { get; set; }

                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                [NameInMap("ExpressSyncId")]
                [Validation(Required=false)]
                public string ExpressSyncId { get; set; }

                [NameInMap("MnsTopic")]
                [Validation(Required=false)]
                public string MnsTopic { get; set; }

                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

        }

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
        /// <para>50DE1383-D4A1-433C-98A6-459C1830A888</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The request result. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Yes.</description></item>
        /// <item><description>false: No.</description></item>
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
