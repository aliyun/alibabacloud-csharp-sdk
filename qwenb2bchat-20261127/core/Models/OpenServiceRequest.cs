// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class OpenServiceRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to actually activate the service. This is a required JSON Boolean value with no default value. <c>false</c> only verifies the interface, authentication, identity, and request parameters, and returns <c>TEST_OK</c> upon success without actual activation. <c>true</c> initiates service activation; if <c>OPENING</c> is returned, it is still being processed. Repeatedly sending <c>true</c> is still an activation operation, not a read-only status query. The strings <c>&quot;true&quot;</c> and <c>&quot;false&quot;</c> are invalid.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("openBenefits")]
        [Validation(Required=false)]
        public bool? OpenBenefits { get; set; }

        /// <summary>
        /// <para>The tenant name displayed in the management console during the initial self-service activation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample Technology</para>
        /// </summary>
        [NameInMap("tenantName")]
        [Validation(Required=false)]
        public string TenantName { get; set; }

    }

}
