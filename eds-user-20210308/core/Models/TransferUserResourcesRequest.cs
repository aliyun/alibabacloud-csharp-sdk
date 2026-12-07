// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class TransferUserResourcesRequest : TeaModel {
        /// <summary>
        /// <para>The channel.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENTERPRISE</para>
        /// </summary>
        [NameInMap("BusinessChannel")]
        [Validation(Required=false)]
        public string BusinessChannel { get; set; }

        /// <summary>
        /// <para>The identifier of the user from whom resources are transferred.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4e7ca1b29d80****</para>
        /// </summary>
        [NameInMap("SourceUser")]
        [Validation(Required=false)]
        public string SourceUser { get; set; }

        /// <summary>
        /// <para>The identifier of the user who accepts the resources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4e7ca1b29d80****i2r</para>
        /// </summary>
        [NameInMap("TargetUser")]
        [Validation(Required=false)]
        public string TargetUser { get; set; }

    }

}
