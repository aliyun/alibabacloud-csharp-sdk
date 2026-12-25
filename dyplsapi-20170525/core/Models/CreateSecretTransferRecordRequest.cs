// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dyplsapi20170525.Models
{
    public class CreateSecretTransferRecordRequest : TeaModel {
        /// <summary>
        /// <para>The key of the new number pool after migration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FC111111</para>
        /// </summary>
        [NameInMap("LastPartnerKey")]
        [Validation(Required=false)]
        public string LastPartnerKey { get; set; }

        /// <summary>
        /// <para>The numbers to migrate. You can specify a single number or multiple numbers. A maximum of 500 numbers can be migrated at a time. Separate multiple numbers with line breaks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>198xxxxxxxx
        /// 138xxxxxxx</para>
        /// </summary>
        [NameInMap("NumberList")]
        [Validation(Required=false)]
        public string NumberList { get; set; }

        /// <summary>
        /// <para>The key of the original number pool to be migrated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FC123456</para>
        /// </summary>
        [NameInMap("OriginPartnerKey")]
        [Validation(Required=false)]
        public string OriginPartnerKey { get; set; }

    }

}
