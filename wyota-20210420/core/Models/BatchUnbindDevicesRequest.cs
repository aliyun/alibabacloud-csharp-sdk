// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class BatchUnbindDevicesRequest : TeaModel {
        /// <summary>
        /// <para>The user information.</para>
        /// </summary>
        [NameInMap("BatchUnbindDevicesParams")]
        [Validation(Required=false)]
        public List<BatchUnbindDevicesRequestBatchUnbindDevicesParams> BatchUnbindDevicesParams { get; set; }
        public class BatchUnbindDevicesRequestBatchUnbindDevicesParams : TeaModel {
            /// <summary>
            /// <para>The language identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zh-CN</para>
            /// </summary>
            [NameInMap("AcceptLanguage")]
            [Validation(Required=false)]
            public string AcceptLanguage { get; set; }

            /// <summary>
            /// <para>The AD domain.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ad.example.com</para>
            /// </summary>
            [NameInMap("AdDomain")]
            [Validation(Required=false)]
            public string AdDomain { get; set; }

            /// <summary>
            /// <para>The directory ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d-83k2example</para>
            /// </summary>
            [NameInMap("DirectoryId")]
            [Validation(Required=false)]
            public string DirectoryId { get; set; }

            /// <summary>
            /// <para>The user ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user-001</para>
            /// </summary>
            [NameInMap("EndUserId")]
            [Validation(Required=false)]
            public string EndUserId { get; set; }

            /// <summary>
            /// <para>The user type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SIMPLE</para>
            /// </summary>
            [NameInMap("UserType")]
            [Validation(Required=false)]
            public string UserType { get; set; }

        }

    }

}
