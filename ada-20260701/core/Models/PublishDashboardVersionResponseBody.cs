// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class PublishDashboardVersionResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identity of the request. This ID is used for Tracing Analysis and troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The incremented Revision of the dashboard after a successful publish. Pass this value as ExpectedRevision in subsequent write operations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef.3</para>
        /// </summary>
        [NameInMap("Revision")]
        [Validation(Required=false)]
        public string Revision { get; set; }

    }

}
