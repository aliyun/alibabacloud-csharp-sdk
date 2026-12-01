// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class OpenServiceRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to activate the service. This is a required JSON boolean value with no default value. Set to <c>false</c> to validate the API, authentication, identity, and request parameters only. A successful validation returns <c>TEST_OK</c> without actual activation. Set to <c>true</c> to initiate service activation. If <c>OPENING</c> is returned, the activation is still in progress. Repeatedly sending <c>true</c> still triggers an activation operation and is not a read-only status query. String values such as <c>true</c> or <c>false</c> are invalid.</para>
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
