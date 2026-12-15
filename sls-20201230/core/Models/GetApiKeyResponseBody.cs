// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetApiKeyResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of logstores that allow write operations.</para>
        /// </summary>
        [NameInMap("allowedStores")]
        [Validation(Required=false)]
        public List<string> AllowedStores { get; set; }

        /// <summary>
        /// <para>The plaintext API key.</para>
        /// 
        /// <b>Example:</b>
        /// <apiKey-plaintext>
        /// </summary>
        [NameInMap("apiKey")]
        [Validation(Required=false)]
        public string ApiKey { get; set; }

        /// <summary>
        /// <para>The name of the API key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-apikey-001</para>
        /// </summary>
        [NameInMap("apiKeyName")]
        [Validation(Required=false)]
        public string ApiKeyName { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// <para>The value is a UNIX timestamp in milliseconds, which indicates the number of milliseconds that have elapsed since January 1, 1970, 00:00:00 UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1788420000</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public int? CreateTime { get; set; }

        /// <summary>
        /// <para>The description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Enabled / Disabled</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The update time.</para>
        /// <para>The value is a UNIX timestamp in milliseconds, which indicates the number of milliseconds that have elapsed since January 1, 1970, 00:00:00 UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1788420000</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public int? UpdateTime { get; set; }

    }

}
