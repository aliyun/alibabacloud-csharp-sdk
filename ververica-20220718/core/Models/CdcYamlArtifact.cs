// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class CdcYamlArtifact : TeaModel {
        /// <summary>
        /// <para>The full URL paths of additional dependency files.</para>
        /// </summary>
        [NameInMap("additionalDependencies")]
        [Validation(Required=false)]
        public List<string> AdditionalDependencies { get; set; }

        /// <summary>
        /// <para>The code for the data ingestion job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>source:
        ///   type: mysql
        ///   name: MySQL Source
        ///   host: localhost
        ///   port: 3306
        ///   username: admin
        ///   password: <yourPassword>
        ///   tables: mydb.orders
        /// sink:
        ///   type: paimon
        ///   name: Paimon Sink
        ///   catalog.properties.metastore: filesystem
        ///   catalog.properties.warehouse: /path/warehouse</para>
        /// </summary>
        [NameInMap("cdcYaml")]
        [Validation(Required=false)]
        public string CdcYaml { get; set; }

    }

}
