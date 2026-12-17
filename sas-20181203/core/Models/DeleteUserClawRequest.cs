// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteUserClawRequest : TeaModel {
        /// <summary>
        /// <para>The unique ID of the SasClaw instance to be deleted. The ID is a 32-character hexadecimal string without hyphens, formatted as a UUID. This parameter is required. If it is empty, a PARAM_ERROR error is returned. If the instance does not exist or does not belong to the current account, a NOT_FOUND error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b7e2f9a4c1d84e6f9a0b3c5d7e8f1a2b</para>
        /// </summary>
        [NameInMap("ClawId")]
        [Validation(Required=false)]
        public string ClawId { get; set; }

    }

}
