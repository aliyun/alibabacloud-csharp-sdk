// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class OpenServiceRequest : TeaModel {
        /// <summary>
        /// <para>Required. The JSON boolean value with no default value. If set to false, the API only validates the interface, authentication, identity, and request parameters, and returns TEST_OK upon success without actual activation. If set to true, the API initiates service activation. If OPENING is returned, the activation is still being processed. Repeatedly sending true still triggers the activation operation and is not a read-only status query. String values such as true or false are invalid.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("openBenefits")]
        [Validation(Required=false)]
        public bool? OpenBenefits { get; set; }

    }

}
