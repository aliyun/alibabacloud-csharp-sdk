// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateUserClawRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>sk-demo****</para>
        /// </summary>
        [NameInMap("ApiKey")]
        [Validation(Required=false)]
        public string ApiKey { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>b7e2f9a4c1d84e6f9a0b3c5d7e8f1a2b</para>
        /// </summary>
        [NameInMap("ClawId")]
        [Validation(Required=false)]
        public string ClawId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>demo-description</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>qwen-plus</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1.2.XX.XX</para>
        /// </summary>
        [NameInMap("WhiteIp")]
        [Validation(Required=false)]
        public string WhiteIp { get; set; }

    }

}
