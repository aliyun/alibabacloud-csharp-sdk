// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class DeprovisionExternalApplicationRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the external application installed for the current account. You can obtain the ID by calling <c>ListExternalApplications</c> or <c>ListApplicationProvisionInfos</c> (<c>SourceType=external</c>). If the application is not installed, you must call <c>ProvisionExternalApplication</c> to install it before you can call this operation to uninstall it.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>417273362044613****</para>
        /// </summary>
        [NameInMap("AppId")]
        [Validation(Required=false)]
        public string AppId { get; set; }

    }

}
