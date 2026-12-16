// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ForceDeleteSourceRequest : TeaModel {
        /// <summary>
        /// <para>The short-term confirmation token returned by the preview. This parameter is required when dryRun is set to false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Zm9yY2UgZGVsZXRlIGRvY3VtZW50YXRpb24gdG9rZW4</para>
        /// </summary>
        [NameInMap("confirmationToken")]
        [Validation(Required=false)]
        public string ConfirmationToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Preview only.</description></item>
        /// <item><description>false: The user has verified and confirmed the deletion.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("dryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

    }

}
