// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DataStorageItem : TeaModel {
        /// <summary>
        /// <para>The category of the stored data. For example, trace indicates Tracing Analysis data, and metric indicates metric data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>trace</para>
        /// </summary>
        [NameInMap("dataType")]
        [Validation(Required=false)]
        public string DataType { get; set; }

        /// <summary>
        /// <para>The name of the Simple Log Service (SLS) project to which the data belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>proj-xtrace-xxxxx</para>
        /// </summary>
        [NameInMap("project")]
        [Validation(Required=false)]
        public string Project { get; set; }

        /// <summary>
        /// <para>The ID of the region where the storage project is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The name of the store, which represents the name of a Logstore or Metricstore. The storage type is specified by storeType.</para>
        /// 
        /// <b>Example:</b>
        /// <para>logstore-tracing</para>
        /// </summary>
        [NameInMap("storeName")]
        [Validation(Required=false)]
        public string StoreName { get; set; }

        /// <summary>
        /// <para>The storage type. For example, logStore indicates a Logstore, and metricStore indicates a Metricstore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>logStore</para>
        /// </summary>
        [NameInMap("storeType")]
        [Validation(Required=false)]
        public string StoreType { get; set; }

    }

}
