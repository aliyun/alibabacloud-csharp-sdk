// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateStoreViewRequest : TeaModel {
        /// <summary>
        /// <para>The name of the storeview.</para>
        /// <list type="bullet">
        /// <item><description>The name can contain only lowercase letters, digits, and underscores (_).</description></item>
        /// <item><description>The name must start with a lowercase letter.</description></item>
        /// <item><description>The name must be 3 to 62 characters in length.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my_storeview</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The type of the storeview. Two types are supported. Set storeType to metricstore when you create a storeview for a Metricstore, and to logstore when you create a storeview for a Logstore.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>logstore</para>
        /// </summary>
        [NameInMap("storeType")]
        [Validation(Required=false)]
        public string StoreType { get; set; }

        /// <summary>
        /// <para>The list of Logstores or Metricstores.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("stores")]
        [Validation(Required=false)]
        public List<StoreViewStore> Stores { get; set; }

    }

}
