// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class PutIngestProcessorRequest : TeaModel {
        /// <summary>
        /// <para>The configuration details of the write processor.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("configuration")]
        [Validation(Required=false)]
        public IngestProcessorConfiguration Configuration { get; set; }

        /// <summary>
        /// <para>The description of the write processor.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Extract fields from Nginx logs by using regular expressions</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name of the write processor.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Nginx log parsing</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

    }

}
