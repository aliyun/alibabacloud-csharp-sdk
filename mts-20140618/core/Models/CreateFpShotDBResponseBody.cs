// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class CreateFpShotDBResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the DNA library.</para>
        /// </summary>
        [NameInMap("FpShotDB")]
        [Validation(Required=false)]
        public CreateFpShotDBResponseBodyFpShotDB FpShotDB { get; set; }
        public class CreateFpShotDBResponseBodyFpShotDB : TeaModel {
            /// <summary>
            /// <para>The configuration of the DNA library.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("Config")]
            [Validation(Required=false)]
            public string Config { get; set; }

            /// <summary>
            /// <para>The description of the DNA library.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is a text DNA library</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the DNA library. Save this ID for subsequent calls to related operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>88c6ca184c0e47098a5b665e2a12****</para>
            /// </summary>
            [NameInMap("FpDBId")]
            [Validation(Required=false)]
            public string FpDBId { get; set; }

            /// <summary>
            /// <para>The model ID of the DNA library.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public int? ModelId { get; set; }

            /// <summary>
            /// <para>The name of the DNA library.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-name-****</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The status of the DNA library. After the DNA library is created, the default status is <b>offline</b>. The status automatically transforms to <b>active</b> after spooling is complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>offline</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25818875-5F78-4A13-BEF6-D7393642CA58</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
