// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class ConfigSetUpdateResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the configuration set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a3xxxfee-f95e-459c-a15e-fd5xxxxxx1ba</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A17B27-D521-50DB-872A-2C4C786A304E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
